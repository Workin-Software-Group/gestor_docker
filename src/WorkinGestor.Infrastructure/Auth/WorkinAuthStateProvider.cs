using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;
using WorkinGestor.Application.Auth;
using WorkinGestor.Application.Common;
using WorkinGestor.Application.Kyc;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Auth;

/// <summary>
/// Provedor de estado de autenticação do Gestor. O login (POST /auth/gestor/login) já
/// garante no backend que só uma conta is_admin ativa chega aqui — não há mais probe
/// client-side pra "descobrir" se o usuário é admin: se logou, é admin.
/// </summary>
public sealed class WorkinAuthStateProvider : AuthenticationStateProvider
{
    private readonly IAuthService _authService;
    private readonly ITokenStorage _tokenStorage;
    private readonly IKycService _kycService;
    private readonly ILogger<WorkinAuthStateProvider> _logger;

    public WorkinAuthStateProvider(
        IAuthService authService,
        ITokenStorage tokenStorage,
        IKycService kycService,
        ILogger<WorkinAuthStateProvider> logger)
    {
        _authService = authService;
        _tokenStorage = tokenStorage;
        _kycService = kycService;
        _logger = logger;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var usuario = await _tokenStorage.GetUsuarioAsync();
            return usuario is null ? Anonymous() : new AuthenticationState(BuildPrincipal(usuario));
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

        // A API do KYC pode ser outra (KycBaseUrl) e só aceita token emitido por ela. Falhar
        // aqui não impede o login no Gestor — só a tela de KYC fica sem acesso.
        try { await _kycService.SignInAsync(email, senha, ct); }
        catch (Exception ex) { _logger.LogWarning(ex, "Falha ao autenticar na API do KYC"); }

        NotifyAuthenticationStateChanged(Task.FromResult(
            new AuthenticationState(BuildPrincipal(response.Usuario))));
    }

    /// <summary>
    /// Atualiza o nome guardado na sessão depois que o usuário o altera em "Meu Perfil" —
    /// sem isso a AppBar continuaria mostrando o nome antigo até o próximo login.
    /// </summary>
    public async Task UpdateNomeAsync(string nome)
    {
        var usuario = await _tokenStorage.GetUsuarioAsync();
        var accessToken = await _tokenStorage.GetAccessTokenAsync();
        var refreshToken = await _tokenStorage.GetRefreshTokenAsync();
        if (usuario is null || accessToken is null || refreshToken is null) return;

        usuario.Nome = nome;
        await _tokenStorage.SetAsync(accessToken, refreshToken, usuario);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(BuildPrincipal(usuario))));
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
    /// Encerra a sessão localmente sem chamar /auth/logout — usado quando a API já
    /// rejeitou o token (401/403), então não há sentido em tentar mais uma chamada
    /// autenticada.
    /// </summary>
    public async Task ForceSignOutAsync()
    {
        await _tokenStorage.ClearAsync();
        NotifyAuthenticationStateChanged(Task.FromResult(Anonymous()));
    }

    private static AuthenticationState Anonymous() =>
        new(new ClaimsPrincipal(new ClaimsIdentity()));

    private static ClaimsPrincipal BuildPrincipal(UsuarioBasico u)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, u.Id),
            new(ClaimTypes.Name, u.Nome),
            new(ClaimTypes.Email, u.Email),
            new(ClaimTypes.Role, "Admin"),
        };

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "Workin"));
    }
}
