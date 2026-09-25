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

    public ProtectedSessionTokenStorage(ProtectedSessionStorage storage) => _storage = storage;

    public async Task SetAsync(string accessToken, string refreshToken, UsuarioBasico usuario)
    {
        await _storage.SetAsync(KeyAccessToken, accessToken);
        await _storage.SetAsync(KeyRefreshToken, refreshToken);
        await _storage.SetAsync(KeyUsuario, JsonSerializer.Serialize(usuario));
    }

    public async Task<string?> GetAccessTokenAsync()
    {
        var r = await _storage.GetAsync<string>(KeyAccessToken);
        return r.Success ? r.Value : null;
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
        await _storage.DeleteAsync(KeyAccessToken);
        await _storage.DeleteAsync(KeyRefreshToken);
        await _storage.DeleteAsync(KeyUsuario);
        await _storage.DeleteAsync(KeyKycAccessToken);
    }
}
