using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;
using WorkinGestor.Application.Auth;
using WorkinGestor.Application.Common;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Auth;

/// <summary>
/// AuthenticationStateProvider customizado da aplicação.
/// Orquestra: login na API → armazena tokens → sonda /admin/metrics pra detectar admin →
/// monta ClaimsPrincipal e notifica os componentes da árvore Blazor.
/// </summary>
public sealed class WorkinAuthStateProvider : AuthenticationStateProvider
{
    public const string TipoUsuarioClaimType = "tipo_usuario";
    public const string IsAdminClaimType = "is_admin";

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
        var usuario = await _tokenStorage.GetUsuarioAsync();
        return new AuthenticationState(BuildPrincipal(usuario));
    }

    /// <summary>
    /// Faz login com email/senha, persiste tokens, sonda permissão de admin e notifica mudança de estado.
    /// Lança <see cref="ApiException"/> se as credenciais forem inválidas ou houver erro de rede.
    /// </summary>
    public async Task SignInAsync(string email, string senha, CancellationToken ct = default)
    {
        _logger.LogInformation("SignIn: iniciando login para {Email}", email);

        var response = await _authService.LoginAsync(email, senha, ct);
        _logger.LogInformation("SignIn: login OK. user.id={Id} user.tipo={Tipo}",
            response.Usuario.Id, response.Usuario.TipoUsuario);

        // Persiste tokens antes de sondar admin (o handler precisa do token no storage).
        await _tokenStorage.SetAsync(response.AccessToken, response.RefreshToken, response.Usuario);

        // Sonda /admin/metrics — 200 = admin, 403 = não-admin.
        var isAdmin = await ProbeAdminAsync(ct);
        response.Usuario.IsAdmin = isAdmin;
        _logger.LogInformation("SignIn: IsAdmin definido como {IsAdmin}", isAdmin);

        // Atualiza storage com flag de admin definido.
        await _tokenStorage.SetAsync(response.AccessToken, response.RefreshToken, response.Usuario);

        var principal = BuildPrincipal(response.Usuario);
        _logger.LogInformation(
            "SignIn: principal montado. IsAuthenticated={IsAuth} Roles=[{Roles}]",
            principal.Identity?.IsAuthenticated,
            string.Join(",", principal.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value)));

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(principal)));
        _logger.LogInformation("SignIn: NotifyAuthenticationStateChanged disparado");
    }

    /// <summary>
    /// Encerra a sessão: invalida o refresh token na API (best-effort) e limpa storage local.
    /// </summary>
    public async Task SignOutAsync(CancellationToken ct = default)
    {
        var refreshToken = await _tokenStorage.GetRefreshTokenAsync();
        if (!string.IsNullOrEmpty(refreshToken))
        {
            try
            {
                await _authService.LogoutAsync(refreshToken, ct);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Logout remoto falhou — limpando estado local mesmo assim");
            }
        }

        await _tokenStorage.ClearAsync();
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(BuildPrincipal(null))));
    }

    /// <summary>
    /// Tenta hidratar o estado de autenticação a partir do storage do navegador
    /// (chame de OnAfterRenderAsync da MainLayout). Notifica mudança se conseguir hidratar.
    /// </summary>
    public async Task<bool> TryRestoreSessionAsync()
    {
        if (_tokenStorage is not ProtectedSessionTokenStorage hydratable)
            return false;

        var restored = await hydratable.TryHydrateAsync();
        if (restored)
        {
            var usuario = await _tokenStorage.GetUsuarioAsync();
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(BuildPrincipal(usuario))));
        }
        return restored;
    }

    private async Task<bool> ProbeAdminAsync(CancellationToken ct)
    {
        // Sondagem mínima: chama GET /admin/metrics e olha o status code:
        //   200 → é admin
        //   403 → não é admin
        //   qualquer outra coisa → assume não-admin com aviso.
        //
        // IMPORTANTE: injetamos o header Authorization MANUALMENTE aqui, em vez de depender
        // do WorkinAuthorizationHandler. Isso porque o handler é resolvido pela DI do HttpClient
        // factory e pode pegar uma instância de ITokenStorage diferente da que acabou de receber
        // o token via SetAsync (timing/escopo). Setar o header explicitamente elimina o problema.
        try
        {
            var token = await _tokenStorage.GetAccessTokenAsync();
            if (string.IsNullOrEmpty(token))
            {
                _logger.LogWarning("ProbeAdmin: sem access token");
                return false;
            }

            using var request = new HttpRequestMessage(HttpMethod.Get, "admin/metrics");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            using var response = await _api.SendRawAsync(request, ct);

            _logger.LogInformation("ProbeAdmin: status {StatusCode}", response.StatusCode);

            if (response.StatusCode == HttpStatusCode.OK)
                return true;

            if (response.StatusCode == HttpStatusCode.Forbidden)
                return false;

            // Loga o corpo da resposta pra ajudar a diagnosticar status inesperados (401, 500, etc.)
            var body = await response.Content.ReadAsStringAsync(ct);
            _logger.LogWarning(
                "ProbeAdmin: status inesperado {StatusCode}. Body: {Body}",
                response.StatusCode, body);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "ProbeAdmin: falha ao sondar /admin/metrics — assumindo não-admin");
            return false;
        }
    }

    private static ClaimsPrincipal BuildPrincipal(UsuarioBasico? usuario)
    {
        if (usuario is null)
            return new ClaimsPrincipal(new ClaimsIdentity());

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id),
            new(ClaimTypes.Name, usuario.Nome),
            new(ClaimTypes.Email, usuario.Email),
            new(TipoUsuarioClaimType, usuario.TipoUsuario),
            new(IsAdminClaimType, usuario.IsAdmin.ToString().ToLowerInvariant()),
        };

        if (usuario.IsAdmin)
        {
            claims.Add(new Claim(ClaimTypes.Role, "Admin"));
        }
        if (usuario.TipoUsuario is "PRESTADOR" or "AMBOS")
        {
            claims.Add(new Claim(ClaimTypes.Role, "Prestador"));
        }
        if (usuario.TipoUsuario is "CLIENTE" or "AMBOS")
        {
            claims.Add(new Claim(ClaimTypes.Role, "Cliente"));
        }

        var identity = new ClaimsIdentity(claims, authenticationType: "Bearer");
        return new ClaimsPrincipal(identity);
    }
}
