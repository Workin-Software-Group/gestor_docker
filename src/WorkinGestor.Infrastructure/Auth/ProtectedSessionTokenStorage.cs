using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.Extensions.Logging;
using WorkinGestor.Application.Auth;

namespace WorkinGestor.Infrastructure.Auth;

/// <summary>
/// Armazena tokens no <see cref="ProtectedSessionStorage"/> (criptografado pelo Data Protection,
/// persistido na sessão do browser) e mantém cache em memória pra evitar JS interop a cada chamada.
/// Comportamento: tokens somem quando a aba é fechada.
/// </summary>
internal sealed class ProtectedSessionTokenStorage : ITokenStorage
{
    private const string AccessTokenKey = "workin_access";
    private const string RefreshTokenKey = "workin_refresh";
    private const string UsuarioKey = "workin_user";

    private readonly ProtectedSessionStorage _storage;
    private readonly ILogger<ProtectedSessionTokenStorage> _logger;

    // Cache em memória — populado por SetAsync (após login) ou por TryHydrateAsync (após primeiro render).
    private string? _accessToken;
    private string? _refreshToken;
    private UsuarioBasico? _usuario;
    private bool _hydrated;

    public ProtectedSessionTokenStorage(
        ProtectedSessionStorage storage,
        ILogger<ProtectedSessionTokenStorage> logger)
    {
        _storage = storage;
        _logger = logger;
    }

    public Task<string?> GetAccessTokenAsync() => Task.FromResult(_accessToken);

    public Task<string?> GetRefreshTokenAsync() => Task.FromResult(_refreshToken);

    public Task<UsuarioBasico?> GetUsuarioAsync() => Task.FromResult(_usuario);

    public async Task SetAsync(string accessToken, string refreshToken, UsuarioBasico usuario)
    {
        _accessToken = accessToken;
        _refreshToken = refreshToken;
        _usuario = usuario;
        _hydrated = true;

        await _storage.SetAsync(AccessTokenKey, accessToken);
        await _storage.SetAsync(RefreshTokenKey, refreshToken);
        await _storage.SetAsync(UsuarioKey, usuario);
    }

    public async Task ClearAsync()
    {
        _accessToken = null;
        _refreshToken = null;
        _usuario = null;
        _hydrated = true;

        try
        {
            await _storage.DeleteAsync(AccessTokenKey);
            await _storage.DeleteAsync(RefreshTokenKey);
            await _storage.DeleteAsync(UsuarioKey);
        }
        catch (InvalidOperationException ex)
        {
            // JS interop indisponível (ex.: chamada durante prerender) — cache em memória
            // já foi limpo, o navegador limpa o storage da sessão sozinho.
            _logger.LogDebug(ex, "Storage indisponível durante ClearAsync");
        }
    }

    /// <summary>
    /// Tenta hidratar o cache lendo do ProtectedSessionStorage. Chame após o primeiro render
    /// interativo (OnAfterRenderAsync), quando o JS interop já está disponível.
    /// </summary>
    /// <returns>true se hidratou com sucesso, false caso contrário.</returns>
    public async Task<bool> TryHydrateAsync()
    {
        if (_hydrated)
            return _usuario is not null;

        try
        {
            var accessResult = await _storage.GetAsync<string>(AccessTokenKey);
            var refreshResult = await _storage.GetAsync<string>(RefreshTokenKey);
            var userResult = await _storage.GetAsync<UsuarioBasico>(UsuarioKey);

            _hydrated = true;

            if (accessResult.Success && refreshResult.Success && userResult.Success && userResult.Value is not null)
            {
                _accessToken = accessResult.Value;
                _refreshToken = refreshResult.Value;
                _usuario = userResult.Value;
                return true;
            }
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogDebug(ex, "Storage ainda indisponível");
        }

        return false;
    }
}
