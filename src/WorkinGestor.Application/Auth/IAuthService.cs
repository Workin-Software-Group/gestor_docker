using WorkinGestor.Application.Metrics;

namespace WorkinGestor.Application.Auth;

public interface IAuthService
{
    /// <summary>POST /auth/login — login comum da API (qualquer usuário ativo, admin ou não).</summary>
    Task<LoginResponse> LoginAsync(string email, string senha, CancellationToken ct = default);

    /// <summary>
    /// Sonda GET /admin/metrics com o token recém-emitido: 200 = admin (devolve as métricas, que o
    /// Dashboard reaproveita), 401/403 = não-admin. A API não devolve "is_admin" no login, então
    /// essa é a forma de saber. Se /admin/metrics der erro de servidor (5xx), confirma por
    /// GET /admin/users?limit=1 — admin sem métricas — para uma métrica quebrada na API não
    /// travar o login.
    /// </summary>
    Task<AdminProbeResult> ProbeAdminAsync(string accessToken, CancellationToken ct = default);

    /// <summary>POST /auth/refresh — renova access token.</summary>
    Task<LoginResponse> RefreshAsync(string refreshToken, CancellationToken ct = default);

    /// <summary>POST /auth/forgot-password — envia código de verificação por e-mail (sempre "sucesso", mesmo se o e-mail não existir).</summary>
    Task ForgotPasswordAsync(string email, CancellationToken ct = default);

    /// <summary>POST /auth/verify-reset-code — confirma que o código de 6 dígitos é válido antes de pedir a nova senha.</summary>
    Task VerifyResetCodeAsync(string email, string codigo, CancellationToken ct = default);

    /// <summary>POST /auth/reset-password — troca a senha usando o código validado.</summary>
    Task ResetPasswordAsync(string email, string codigo, string novaSenha, CancellationToken ct = default);

    /// <summary>POST /auth/logout — invalida o refresh token na blacklist do Redis (o endpoint exige o refresh token, não o access token).</summary>
    Task LogoutAsync(string refreshToken, CancellationToken ct = default);
}

/// <summary>Resultado da sondagem de admin. <see cref="Metrics"/> é null quando /admin/metrics falhou.</summary>
public sealed record AdminProbeResult(bool IsAdmin, DashboardMetrics? Metrics);
