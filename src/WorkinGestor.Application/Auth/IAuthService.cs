namespace WorkinGestor.Application.Auth;

/// <summary>
/// Serviço de autenticação contra a API Workin.
/// Implementação fica em Infrastructure/Auth/AuthService.cs.
/// </summary>
public interface IAuthService
{
    /// <summary>POST /auth/login — retorna access/refresh tokens + dados do usuário.</summary>
    Task<LoginResponse> LoginAsync(string email, string senha, CancellationToken ct = default);

    /// <summary>POST /auth/refresh — troca um refresh token por novo par de tokens.</summary>
    Task<LoginResponse> RefreshAsync(string refreshToken, CancellationToken ct = default);

    /// <summary>POST /auth/logout — invalida o refresh token no Redis da API.</summary>
    Task LogoutAsync(string refreshToken, CancellationToken ct = default);

    /// <summary>POST /auth/forgot-password — dispara e-mail de redefinição.</summary>
    Task ForgotPasswordAsync(string email, CancellationToken ct = default);
}
