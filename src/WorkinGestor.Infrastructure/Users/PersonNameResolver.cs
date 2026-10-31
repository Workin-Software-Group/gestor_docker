using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using WorkinGestor.Application.Common;
using WorkinGestor.Application.Users;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Users;

internal sealed class PersonNameResolver : IPersonNameResolver
{
    // Uma tela pode pedir 20+ nomes de uma vez e cada chamada à API leva mais de 1 s:
    // limita as simultâneas para não afogar a API.
    private readonly SemaphoreSlim _gate = new(6);
    private readonly ConcurrentDictionary<string, Lazy<Task<string?>>> _cache = new();
    private readonly WorkinApiClient _api;
    private readonly ILogger<PersonNameResolver> _logger;

    public PersonNameResolver(WorkinApiClient api, ILogger<PersonNameResolver> logger)
    {
        _api = api;
        _logger = logger;
    }

    public Task<string?> GetUserNameAsync(string usuarioId) =>
        GetAsync("u:" + usuarioId, $"admin/users/{Uri.EscapeDataString(usuarioId)}");

    public Task<string?> GetProviderNameAsync(string prestadorId) =>
        GetAsync("p:" + prestadorId, $"providers/{Uri.EscapeDataString(prestadorId)}");

    // Pedidos repetidos do mesmo ID (ex.: o mesmo cliente em várias linhas) compartilham a mesma chamada.
    private Task<string?> GetAsync(string key, string path) =>
        _cache.GetOrAdd(key, _ => new Lazy<Task<string?>>(() => FetchAsync(key, path))).Value;

    private async Task<string?> FetchAsync(string key, string path)
    {
        await _gate.WaitAsync();
        try
        {
            var data = await _api.GetAsync<JsonElement>(path);
            return ReadName(data);
        }
        catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null; // não existe (ou foi removido): fica em cache, a tela mostra o ID
        }
        catch (Exception ex)
        {
            // Não guarda a falha: a próxima tela que pedir tenta de novo.
            _logger.LogDebug(ex, "Não foi possível obter o nome de {Path}", path);
            _cache.TryRemove(key, out _);
            return null;
        }
        finally
        {
            _gate.Release();
        }
    }

    // O nome vem em "nome" ou dentro de "usuario" (detalhe do prestador e, conforme a versão, do usuário).
    private static string? ReadName(JsonElement data)
    {
        if (data.ValueKind != JsonValueKind.Object) return null;
        if (data.TryGetProperty("nome", out var nome) && nome.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(nome.GetString()))
            return nome.GetString();
        if (data.TryGetProperty("usuario", out var usuario))
            return ReadName(usuario);
        return null;
    }
}
