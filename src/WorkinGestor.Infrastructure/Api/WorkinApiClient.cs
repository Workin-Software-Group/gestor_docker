using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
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

    public WorkinApiClient(HttpClient http, ITokenStorage tokenStorage)
    {
        _http = http;
        _tokenStorage = tokenStorage;
    }

    /// <summary>
    /// Disparado sempre que uma resposta 401/403 chega da API (token ausente, expirado,
    /// revogado, ou de audience errada). O layout se inscreve nisso pra encerrar a sessão
    /// local e mandar de volta pro login, sem precisar que cada tela trate o erro na mão.
    /// </summary>
    public event Action? OnUnauthorized;

    /// <summary>
    /// Remove a "/" inicial do path se houver. HttpClient com BaseAddress trata paths que começam
    /// com "/" como absolutos a partir do host, descartando o /api/v1 do BaseAddress.
    /// </summary>
    private static string NormalizePath(string path) => path.TrimStart('/');

    /// <summary>URL base da API principal (ex.: http://localhost:8000/api/v1/).</summary>
    public Uri? BaseAddress => _http.BaseAddress;

    /// <summary>True se a URI é relativa ou aponta pro mesmo host do BaseAddress (a API principal).</summary>
    private bool IsApiPrincipal(Uri? uri) =>
        uri is null || !uri.IsAbsoluteUri || _http.BaseAddress is null
        || Uri.Compare(uri, _http.BaseAddress, UriComponents.SchemeAndServer, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) == 0;

    /// <summary>
    /// Cria uma <see cref="HttpRequestMessage"/> com o header Authorization Bearer já injetado
    /// (se houver token no storage). Use isso em vez de criar HttpRequestMessage diretamente.
    /// </summary>
    private async Task<HttpRequestMessage> CreateAuthorizedRequestAsync(
        HttpMethod method, string path, HttpContent? content = null)
    {
        var request = new HttpRequestMessage(method, NormalizePath(path));
        if (content is not null) request.Content = content;

        // Path absoluto pra outro host = API do KYC (KycBaseUrl), que só aceita token emitido por ela.
        var token = IsApiPrincipal(request.RequestUri)
            ? await _tokenStorage.GetAccessTokenAsync()
            : await _tokenStorage.GetKycAccessTokenAsync();
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        return request;
    }

    /// <summary>GET retornando apenas o conteúdo de "data".</summary>
    public async Task<T> GetAsync<T>(string path, CancellationToken ct = default)
    {
        using var request = await CreateAuthorizedRequestAsync(HttpMethod.Get, path);
        using var response = await _http.SendAsync(request, ct);
        return await UnwrapAsync<T>(response, ct);
    }

    /// <summary>GET retornando "data" + "meta" como um <see cref="PagedResult{T}"/>.</summary>
    public async Task<PagedResult<T>> GetPagedAsync<T>(string path, CancellationToken ct = default)
    {
        using var request = await CreateAuthorizedRequestAsync(HttpMethod.Get, path);
        using var response = await _http.SendAsync(request, ct);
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
        using var request = await CreateAuthorizedRequestAsync(HttpMethod.Get, path);
        using var response = await _http.SendAsync(request, ct);
        await EnsureSuccessAsync(response, ct);

        return await response.Content.ReadFromJsonAsync<ApiResponse<T>>(JsonOptions, ct)
            ?? throw new ApiException(response.StatusCode, "EMPTY_RESPONSE", "Resposta vazia da API");
    }

    /// <summary>POST com body JSON, retornando o conteúdo de "data".</summary>
    public async Task<TResponse> PostAsync<TResponse>(string path, object? body, CancellationToken ct = default)
    {
        var content = body is null ? null : JsonContent.Create(body, options: JsonOptions);
        using var request = await CreateAuthorizedRequestAsync(HttpMethod.Post, path, content);
        using var response = await _http.SendAsync(request, ct);
        return await UnwrapAsync<TResponse>(response, ct);
    }

    /// <summary>POST sem esperar retorno tipado (ex.: logout).</summary>
    public async Task PostAsync(string path, object? body, CancellationToken ct = default)
    {
        var content = body is null ? null : JsonContent.Create(body, options: JsonOptions);
        using var request = await CreateAuthorizedRequestAsync(HttpMethod.Post, path, content);
        using var response = await _http.SendAsync(request, ct);
        await EnsureSuccessAsync(response, ct);
    }

    /// <summary>PATCH com body JSON, retornando o conteúdo de "data".</summary>
    public async Task<TResponse> PatchAsync<TResponse>(string path, object? body, CancellationToken ct = default)
    {
        var content = body is null ? null : JsonContent.Create(body, options: JsonOptions);
        using var request = await CreateAuthorizedRequestAsync(HttpMethod.Patch, path, content);
        using var response = await _http.SendAsync(request, ct);
        return await UnwrapAsync<TResponse>(response, ct);
    }

    /// <summary>PUT com body JSON, retornando o conteúdo de "data".</summary>
    public async Task<TResponse> PutAsync<TResponse>(string path, object? body, CancellationToken ct = default)
    {
        var content = body is null ? null : JsonContent.Create(body, options: JsonOptions);
        using var request = await CreateAuthorizedRequestAsync(HttpMethod.Put, path, content);
        using var response = await _http.SendAsync(request, ct);
        return await UnwrapAsync<TResponse>(response, ct);
    }

    /// <summary>DELETE sem retorno tipado. Usado para soft delete e ações idempotentes.</summary>
    public async Task DeleteAsync(string path, CancellationToken ct = default)
    {
        using var request = await CreateAuthorizedRequestAsync(HttpMethod.Delete, path);
        using var response = await _http.SendAsync(request, ct);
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
        // em KycBaseUrl) recusar o token não significa que o login do Gestor caiu.
        if (IsApiPrincipal(response.RequestMessage?.RequestUri) &&
            response.StatusCode is System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.Forbidden)
        {
            OnUnauthorized?.Invoke();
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
                        Code = errorEl.TryGetProperty("code", out var c) ? c.GetString() ?? "HTTP_ERROR" : "HTTP_ERROR",
                        Message = errorEl.TryGetProperty("message", out var m) ? m.GetString() ?? "" : "",
                        Field = errorEl.TryGetProperty("field", out var f) ? f.GetString() : null,
                    };
                case JsonValueKind.String:
                    return new ApiError { Code = "HTTP_ERROR", Message = errorEl.GetString() ?? "" };
                case JsonValueKind.Array when errorEl.GetArrayLength() > 0:
                    var first = errorEl[0];
                    var msg = first.TryGetProperty("msg", out var mm) ? mm.GetString() : null;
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
}
