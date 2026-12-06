using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using WorkinGestor.Application.Auth;
using WorkinGestor.Application.Common;
using WorkinGestor.Infrastructure.Auth;

namespace WorkinGestor.Infrastructure.Api;

/// <summary>
/// HttpClient tipado que entende o envelope { "data": ..., "meta": ... } da API Workin
/// e converte respostas de erro em <see cref="ApiException"/>.
///
/// O token Bearer é injetado MANUALMENTE em cada request via <see cref="ITokenStorage"/>,
/// em vez de depender de um DelegatingHandler — isso evita problemas de timing/escopo do
/// HttpClientFactory onde o handler poderia ficar com uma instância obsoleta do storage.
///
/// Atenção: por ser typed client, esta classe é TRANSIENT (uma instância por serviço). Tudo que
/// precisa ser único por circuito — evento de sessão caída, trava da renovação — fica em
/// <see cref="ApiSession"/>.
/// </summary>
public sealed class WorkinApiClient
{
    internal static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters =
        {
            new FlexIntJsonConverter(), new FlexNullableIntJsonConverter(),
            // Horários da API chegam em UTC sem "Z" — ver UtcDateTimeJsonConverter.
            new UtcDateTimeJsonConverter(), new UtcNullableDateTimeJsonConverter(),
        },
    };

    private readonly HttpClient _http;
    private readonly ITokenStorage _tokenStorage;
    private readonly ApiSession _session;

    public WorkinApiClient(HttpClient http, ITokenStorage tokenStorage, ApiSession session)
    {
        _http = http;
        _tokenStorage = tokenStorage;
        _session = session;
    }

    /// <summary>
    /// Remove a "/" inicial do path se houver. HttpClient com BaseAddress trata paths que começam
    /// com "/" como absolutos a partir do host, descartando o /api/v1 do BaseAddress.
    /// </summary>
    private static string NormalizePath(string path) => path.TrimStart('/');

    /// <summary>Rotas de autenticação (login, refresh, logout...): um 401 nelas é resposta, não token vencido.</summary>
    private static bool IsAuthPath(string path) =>
        NormalizePath(path).StartsWith("auth/", StringComparison.OrdinalIgnoreCase);

    /// <summary>URL base da API principal (ex.: http://localhost:8000/api/v1/).</summary>
    public Uri? BaseAddress => _http.BaseAddress;

    /// <summary>True se a URI é relativa ou aponta pro mesmo host do BaseAddress (a API principal).</summary>
    private bool IsApiPrincipal(Uri? uri) =>
        uri is null || !uri.IsAbsoluteUri || _http.BaseAddress is null
        || Uri.Compare(uri, _http.BaseAddress, UriComponents.SchemeAndServer, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) == 0;

    /// <summary>
    /// Cria uma <see cref="HttpRequestMessage"/> com o header Authorization Bearer já injetado
    /// (se houver token no storage). Devolve também o token usado, pra saber depois se vale
    /// tentar renová-lo.
    /// </summary>
    private async Task<(HttpRequestMessage Request, string? Token)> CreateAuthorizedRequestAsync(
        HttpMethod method, string path, object? body)
    {
        var request = new HttpRequestMessage(method, NormalizePath(path));
        if (body is not null) request.Content = JsonContent.Create(body, options: JsonOptions);

        // Path absoluto pra outro host = API do KYC (KycBaseUrl), que só aceita token emitido por ela.
        var token = IsApiPrincipal(request.RequestUri)
            ? await _tokenStorage.GetAccessTokenAsync()
            : await _tokenStorage.GetKycAccessTokenAsync();
        if (string.IsNullOrWhiteSpace(token)) return (request, null);

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return (request, token);
    }

    /// <summary>
    /// Envia a request. O access token da API vale 60 minutos: se a API principal responder 401 a
    /// uma request autenticada, renova o token com o refresh token e repete a request uma vez —
    /// sem isso o admin era jogado pra fora do Gestor a cada hora, no meio do trabalho.
    /// </summary>
    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, object? body, CancellationToken ct)
    {
        var (request, token) = await CreateAuthorizedRequestAsync(method, path, body);
        var response = await SendThrottledAsync(request, ct);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized
            && token is not null
            && IsApiPrincipal(request.RequestUri)
            && !IsAuthPath(path)
            && await TryRefreshAsync(token, ct))
        {
            response.Dispose();
            request.Dispose();
            (request, _) = await CreateAuthorizedRequestAsync(method, path, body);
            response = await SendThrottledAsync(request, ct);
        }
        return response;
    }

    // Fila por circuito (ver ApiSession.Throttle). O corpo já vem lido quando SendAsync retorna
    // (ResponseContentRead), então a vaga é liberada só depois da resposta completa.
    private async Task<HttpResponseMessage> SendThrottledAsync(HttpRequestMessage request, CancellationToken ct)
    {
        await _session.Throttle.WaitAsync(ct);
        try { return await _http.SendAsync(request, ct); }
        finally { _session.Throttle.Release(); }
    }

    /// <summary>
    /// Troca o refresh token por um par novo. Só uma renovação por circuito acontece de cada vez
    /// (o refresh token é rotativo: a API invalida o antigo). Quem esperou na trava e encontra um
    /// access token diferente do que usou só repete a request com o novo.
    /// </summary>
    private async Task<bool> TryRefreshAsync(string tokenUsado, CancellationToken ct)
    {
        await _session.RefreshLock.WaitAsync(ct);
        try
        {
            var atual = await _tokenStorage.GetAccessTokenAsync();
            if (string.IsNullOrEmpty(atual)) return false;   // sessão encerrada nesse meio-tempo
            if (atual != tokenUsado) return true;            // outra request já renovou

            var refreshToken = await _tokenStorage.GetRefreshTokenAsync();
            if (string.IsNullOrEmpty(refreshToken)) return false;

            using var request = new HttpRequestMessage(HttpMethod.Post, "auth/refresh")
            {
                Content = JsonContent.Create(new { refresh_token = refreshToken }, options: JsonOptions),
            };
            using var response = await _http.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode) return false;

            var envelope = await response.Content.ReadFromJsonAsync<ApiResponse<LoginResponse>>(JsonOptions, ct);
            var tokens = envelope?.Data;
            if (tokens is null || string.IsNullOrEmpty(tokens.AccessToken) || string.IsNullOrEmpty(tokens.RefreshToken))
                return false;

            await _tokenStorage.UpdateTokensAsync(tokens.AccessToken, tokens.RefreshToken);
            return true;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return false;
        }
        finally
        {
            _session.RefreshLock.Release();
        }
    }

    /// <summary>GET retornando apenas o conteúdo de "data".</summary>
    public async Task<T> GetAsync<T>(string path, CancellationToken ct = default)
    {
        using var response = await SendAsync(HttpMethod.Get, path, null, ct);
        return await UnwrapAsync<T>(response, ct);
    }

    /// <summary>GET retornando "data" + "meta" como um <see cref="PagedResult{T}"/>.</summary>
    public async Task<PagedResult<T>> GetPagedAsync<T>(string path, CancellationToken ct = default)
    {
        using var response = await SendAsync(HttpMethod.Get, path, null, ct);
        await EnsureSuccessAsync(response, ct);

        var envelope = await response.Content.ReadFromJsonAsync<ApiResponse<List<T>>>(JsonOptions, ct)
            ?? throw new ApiException(response.StatusCode, "EMPTY_RESPONSE", "Resposta vazia da API");

        return new PagedResult<T>
        {
            Items = envelope.Data ?? new List<T>(),
            HasMore = envelope.Meta?.HasMore ?? false,
            NextCursor = envelope.Meta?.NextCursor,
        };
    }

    /// <summary>
    /// GET retornando o envelope completo { data, meta } sem desembrulhar — use quando "data" não
    /// é uma lista simples (ex.: um objeto com sub-listas, como reviews/provider/{id}).
    /// </summary>
    public async Task<ApiResponse<T>> GetEnvelopeAsync<T>(string path, CancellationToken ct = default)
    {
        using var response = await SendAsync(HttpMethod.Get, path, null, ct);
        await EnsureSuccessAsync(response, ct);

        return await response.Content.ReadFromJsonAsync<ApiResponse<T>>(JsonOptions, ct)
            ?? throw new ApiException(response.StatusCode, "EMPTY_RESPONSE", "Resposta vazia da API");
    }

    /// <summary>POST com body JSON, retornando o conteúdo de "data".</summary>
    public async Task<TResponse> PostAsync<TResponse>(string path, object? body, CancellationToken ct = default)
    {
        using var response = await SendAsync(HttpMethod.Post, path, body, ct);
        return await UnwrapAsync<TResponse>(response, ct);
    }

    /// <summary>POST sem esperar retorno tipado (ex.: logout).</summary>
    public async Task PostAsync(string path, object? body, CancellationToken ct = default)
    {
        using var response = await SendAsync(HttpMethod.Post, path, body, ct);
        await EnsureSuccessAsync(response, ct);
    }

    /// <summary>PATCH com body JSON, retornando o conteúdo de "data".</summary>
    public async Task<TResponse> PatchAsync<TResponse>(string path, object? body, CancellationToken ct = default)
    {
        using var response = await SendAsync(HttpMethod.Patch, path, body, ct);
        return await UnwrapAsync<TResponse>(response, ct);
    }

    /// <summary>PUT com body JSON, retornando o conteúdo de "data".</summary>
    public async Task<TResponse> PutAsync<TResponse>(string path, object? body, CancellationToken ct = default)
    {
        using var response = await SendAsync(HttpMethod.Put, path, body, ct);
        return await UnwrapAsync<TResponse>(response, ct);
    }

    /// <summary>DELETE sem retorno tipado. Usado para soft delete e ações idempotentes.</summary>
    public async Task DeleteAsync(string path, CancellationToken ct = default)
    {
        using var response = await SendAsync(HttpMethod.Delete, path, null, ct);
        await EnsureSuccessAsync(response, ct);
    }

    /// <summary>
    /// Envia uma request HTTP "crua" e devolve a <see cref="HttpResponseMessage"/> sem desserializar.
    /// Útil para sondagens onde só importa o status code. NÃO injeta token automaticamente —
    /// o caller deve setar Authorization se necessário.
    /// </summary>
    public Task<HttpResponseMessage> SendRawAsync(HttpRequestMessage request, CancellationToken ct = default)
    {
        if (request.RequestUri is not null && !request.RequestUri.IsAbsoluteUri)
        {
            var normalized = NormalizePath(request.RequestUri.OriginalString);
            request.RequestUri = new Uri(normalized, UriKind.Relative);
        }
        return _http.SendAsync(request, ct);
    }

    private async Task<T> UnwrapAsync<T>(HttpResponseMessage response, CancellationToken ct)
    {
        await EnsureSuccessAsync(response, ct);

        var envelope = await response.Content.ReadFromJsonAsync<ApiResponse<T>>(JsonOptions, ct)
            ?? throw new ApiException(response.StatusCode, "EMPTY_RESPONSE", "Resposta vazia da API");

        if (envelope.Data is null)
        {
            throw new ApiException(response.StatusCode, "EMPTY_DATA", "API retornou data vazio");
        }

        return envelope.Data;
    }

    private async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode)
            return;

        // Só derruba a sessão se o 401/403 veio da API principal — uma API secundária (ex.: KYC
        // em KycBaseUrl) recusar o token não significa que o login do Gestor caiu. Rotas de
        // autenticação também não: 401 no login é só "senha errada".
        // Request sem token (ninguém logado ainda) também não: não há sessão para expirar, e
        // derrubar aqui mostrava "Sessão expirada" para quem só abriu o Gestor pela primeira vez.
        var uri = response.RequestMessage?.RequestUri;
        var isAuthRoute = uri is { IsAbsoluteUri: false } && IsAuthPath(uri.OriginalString);
        var hadToken = response.RequestMessage?.Headers.Authorization is not null;
        if (hadToken && IsApiPrincipal(uri) && !isAuthRoute &&
            response.StatusCode is System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.Forbidden)
        {
            _session.RaiseUnauthorized();
        }

        var error = await TryParseErrorAsync(response, ct);

        throw new ApiException(
            response.StatusCode,
            error?.Code ?? "HTTP_ERROR",
            error?.Message ?? $"Erro HTTP {(int)response.StatusCode}",
            error?.Field);
    }

    /// <summary>
    /// A API tem dois formatos de erro em produção: rotas que usam <c>error_response()</c>
    /// devolvem <c>{"error": {code, message, field}}</c>; erros levantados via
    /// <c>HTTPException</c> nas dependencies (token inválido, sem permissão, conta inativa)
    /// caem no handler padrão do FastAPI e viram <c>{"detail": ...}</c> — às vezes um objeto
    /// <c>{code, message}</c>, às vezes só uma string, às vezes (erro de validação 422) uma
    /// lista de erros do Pydantic. Sem isso, todo erro de autenticação/autorização aparecia
    /// como "Erro HTTP 403" genérico na tela, mesmo a API tendo a mensagem certa.
    /// </summary>
    private static async Task<ApiError?> TryParseErrorAsync(HttpResponseMessage response, CancellationToken ct)
    {
        string body;
        try
        {
            body = await response.Content.ReadAsStringAsync(ct);
        }
        catch
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(body)) return null;

        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.ValueKind != JsonValueKind.Object) return null;
            if (!doc.RootElement.TryGetProperty("error", out var errorEl) &&
                !doc.RootElement.TryGetProperty("detail", out errorEl))
            {
                return null;
            }

            switch (errorEl.ValueKind)
            {
                case JsonValueKind.Object:
                    return new ApiError
                    {
                        Code = TryGetString(errorEl, "code") ?? "HTTP_ERROR",
                        Message = TryGetString(errorEl, "message") ?? "",
                        Field = TryGetString(errorEl, "field"),
                    };
                case JsonValueKind.String:
                    return new ApiError { Code = "HTTP_ERROR", Message = errorEl.GetString() ?? "" };
                case JsonValueKind.Array when errorEl.GetArrayLength() > 0:
                    var first = errorEl[0];
                    var msg = first.ValueKind == JsonValueKind.Object ? TryGetString(first, "msg") : null;
                    return new ApiError { Code = "VALIDATION_ERROR", Message = msg ?? "Dados inválidos." };
                default:
                    return null;
            }
        }
        catch (JsonException)
        {
            // Resposta de erro sem JSON válido (ex.: 500 com HTML do nginx)
            return null;
        }
    }

    // GetString() lança InvalidOperationException se o campo não for string (ex.: "field": 0) —
    // e essa exceção escaparia do catch(JsonException) acima, trocando a mensagem da API por um crash.
    private static string? TryGetString(JsonElement el, string name) =>
        el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
}
