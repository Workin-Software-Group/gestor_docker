using System.Text.Json;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using WorkinGestor.Application.Auth;

namespace WorkinGestor.Infrastructure.Auth;

internal sealed class ProtectedSessionTokenStorage : ITokenStorage
{
    private const string KeyAccessToken = "workin_access_token";
    private const string KeyRefreshToken = "workin_refresh_token";
    private const string KeyUsuario = "workin_usuario";
    private const string KeyKycAccessToken = "workin_kyc_access_token";

    private readonly ProtectedSessionStorage _storage;

    // Cópia em memória do access token: toda chamada à API precisa dele, e ler do sessionStorage
    // custa uma ida e volta ao navegador. O serviço é scoped (um por circuito), então não vaza
    // entre usuários.
    private string? _accessToken;

    public ProtectedSessionTokenStorage(ProtectedSessionStorage storage) => _storage = storage;

    public async Task SetAsync(string accessToken, string refreshToken, UsuarioBasico usuario)
    {
        await _storage.SetAsync(KeyAccessToken, accessToken);
        _accessToken = accessToken;
        await _storage.SetAsync(KeyRefreshToken, refreshToken);
        await _storage.SetAsync(KeyUsuario, JsonSerializer.Serialize(usuario));
    }

    public async Task UpdateTokensAsync(string accessToken, string refreshToken)
    {
        await _storage.SetAsync(KeyAccessToken, accessToken);
        _accessToken = accessToken;
        await _storage.SetAsync(KeyRefreshToken, refreshToken);
    }

    public async Task<string?> GetAccessTokenAsync()
    {
        if (_accessToken is not null) return _accessToken;
        var r = await _storage.GetAsync<string>(KeyAccessToken);
        _accessToken = r.Success ? r.Value : null;
        return _accessToken;
    }

    public async Task<string?> GetRefreshTokenAsync()
    {
        var r = await _storage.GetAsync<string>(KeyRefreshToken);
        return r.Success ? r.Value : null;
    }

    public async Task<UsuarioBasico?> GetUsuarioAsync()
    {
        var r = await _storage.GetAsync<string>(KeyUsuario);
        return r.Success && !string.IsNullOrEmpty(r.Value)
            ? JsonSerializer.Deserialize<UsuarioBasico>(r.Value)
            : null;
    }

    public Task SetKycAccessTokenAsync(string accessToken)
        => _storage.SetAsync(KeyKycAccessToken, accessToken).AsTask();

    public async Task<string?> GetKycAccessTokenAsync()
    {
        var r = await _storage.GetAsync<string>(KeyKycAccessToken);
        return r.Success ? r.Value : null;
    }

    public async Task ClearAsync()
    {
        _accessToken = null;
        await _storage.DeleteAsync(KeyAccessToken);
        await _storage.DeleteAsync(KeyRefreshToken);
        await _storage.DeleteAsync(KeyUsuario);
        await _storage.DeleteAsync(KeyKycAccessToken);
    }
}
