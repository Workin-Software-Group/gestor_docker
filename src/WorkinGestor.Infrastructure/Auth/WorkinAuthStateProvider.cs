using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;
using WorkinGestor.Application.Auth;
using WorkinGestor.Application.Common;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Auth;

/// <summary>
/// Provedor de estado de autenticação — login único via POST /auth/login.
/// Depois do login, faz probe em /admin/metrics pra detectar se é admin.
/// </summary>
public sealed class WorkinAuthStateProvider : AuthenticationStateProvider
{
    private readonly IAuthService _authService;
    private readonly ITokenStorage _tokenStorage;
    private readonly WorkinApiClient _api;
    private readonly ILogger<WorkinAuthStateProvider> _logger;

    public WorkinAuthStateProvider(
        IAuthService authService,
        ITokenStorage tokenStorage,
        WorkinApiClient api,
        ILogger<WorkinAuthStateProvider> logger)
    {
        _authService = authService;
        _tokenStorage = tokenStorage;
        _api = api;
        _logger = logger;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var usuario = await _tokenStorage.GetUsuarioAsync();
            if (usuario is null)
                return Anonymous();

            // Re-probe admin a cada montagem (pode mudar entre sessões)
            var isAdmin = await ProbeAdminAsync();
            return new AuthenticationState(BuildPrincipal(usuario, isAdmin));
        }
        catch (InvalidOperationException)
        {
            // Prerender: storage indisponível
            return Anonymous();
        }
    }

    public async Task TryRestoreSessionAsync()
    {
        try
        {
            var state = await GetAuthenticationStateAsync();
            NotifyAuthenticationStateChanged(Task.FromResult(state));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Falha ao restaurar sessão");
        }
    }

    public async Task SignInAsync(string email, string senha, CancellationToken ct = default)
    {
        _logger.LogInformation("SignIn: {Email}", email);
        var response = await _authService.LoginAsync(email, senha, ct);
        await _tokenStorage.SetAsync(response.AccessToken, response.RefreshToken, response.Usuario);

        var isAdmin = await ProbeAdminAsync();
        NotifyAuthenticationStateChanged(Task.FromResult(
            new AuthenticationState(BuildPrincipal(response.Usuario, isAdmin))));
    }

    public async Task SignOutAsync(CancellationToken ct = default)
    {
        var refreshToken = await _tokenStorage.GetRefreshTokenAsync();
        if (!string.IsNullOrEmpty(refreshToken))
        {
            try { await _authService.LogoutAsync(refreshToken, ct); }
            catch (Exception ex) { _logger.LogWarning(ex, "Falha ao chamar /auth/logout"); }
        }
        await _tokenStorage.ClearAsync();
        NotifyAuthenticationStateChanged(Task.FromResult(Anonymous()));
    }

    /// <summary>
    /// Detecta se o usuário é admin chamando GET /admin/metrics.
    /// 200 = admin. 403/401 = não-admin. Qualquer outro erro também é considerado não-admin.
    /// </summary>
    private async Task<bool> ProbeAdminAsync()
    {
        try
        {
            await _api.GetAsync<object>("admin/metrics");
            return true;
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Forbidden || ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Probe admin falhou");
            return false;
        }
    }

    private static AuthenticationState Anonymous() =>
        new(new ClaimsPrincipal(new ClaimsIdentity()));

    private static ClaimsPrincipal BuildPrincipal(UsuarioBasico u, bool isAdmin)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, u.Id),
            new(ClaimTypes.Name, u.Nome),
            new(ClaimTypes.Email, u.Email),
            new("tipo_usuario", u.TipoUsuario),
        };

        if (isAdmin)
            claims.Add(new Claim(ClaimTypes.Role, "Admin"));

        if (u.TipoUsuario == "PRESTADOR" || u.TipoUsuario == "AMBOS")
            claims.Add(new Claim(ClaimTypes.Role, "Prestador"));
        if (u.TipoUsuario == "CLIENTE" || u.TipoUsuario == "AMBOS")
            claims.Add(new Claim(ClaimTypes.Role, "Cliente"));

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "Workin"));
    }
}
