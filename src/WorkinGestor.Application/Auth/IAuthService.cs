namespace WorkinGestor.Application.Auth;

public interface IAuthService
{
    /// <summary>POST /auth/gestor/login — login exclusivo do Gestor (só usuários is_admin ativos).</summary>
    Task<LoginResponse> LoginAsync(string email, string senha, CancellationToken ct = default);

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
