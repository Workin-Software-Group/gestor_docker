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
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new FlexIntJsonConverter(), new FlexNullableIntJsonConverter() },
    };

    private readonly HttpClient _http;
    private readonly ITokenStorage _tokenStorage;

    public WorkinApiClient(HttpClient http, ITokenStorage tokenStorage)
    {
        _http = http;
        _tokenStorage = tokenStorage;
    }

    /// <summary>
    /// Remove a "/" inicial do path se houver. HttpClient com BaseAddress trata paths que começam
    /// com "/" como absolutos a partir do host, descartando o /api/v1 do BaseAddress.
    /// </summary>
    private static string NormalizePath(string path) => path.TrimStart('/');

    /// <summary>
    /// Cria uma <see cref="HttpRequestMessage"/> com o header Authorization Bearer já injetado
    /// (se houver token no storage). Use isso em vez de criar HttpRequestMessage diretamente.
    /// </summary>
    private async Task<HttpRequestMessage> CreateAuthorizedRequestAsync(
        HttpMethod method, string path, HttpContent? content = null)
    {
        var request = new HttpRequestMessage(method, NormalizePath(path));
        if (content is not null) request.Content = content;

        var token = await _tokenStorage.GetAccessTokenAsync();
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

    private static async Task<T> UnwrapAsync<T>(HttpResponseMessage response, CancellationToken ct)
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

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode)
            return;

        ApiError? error = null;
        try
        {
            var envelope = await response.Content.ReadFromJsonAsync<ApiErrorEnvelope>(JsonOptions, ct);
            error = envelope?.Error;
        }
        catch
        {
            // Resposta de erro sem o envelope esperado (ex.: 500 com HTML do nginx)
        }

        throw new ApiException(
            response.StatusCode,
            error?.Code ?? "HTTP_ERROR",
            error?.Message ?? $"Erro HTTP {(int)response.StatusCode}",
            error?.Field);
    }
}
