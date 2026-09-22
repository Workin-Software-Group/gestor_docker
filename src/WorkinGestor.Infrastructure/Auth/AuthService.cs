using WorkinGestor.Application.Auth;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Auth;

internal sealed class AuthService : IAuthService
{
    private readonly WorkinApiClient _api;
    public AuthService(WorkinApiClient api) => _api = api;

    public Task<LoginResponse> LoginAsync(string email, string senha, CancellationToken ct = default)
        => _api.PostAsync<LoginResponse>("auth/gestor/login", new { email, senha }, ct);

    public Task<LoginResponse> RefreshAsync(string refreshToken, CancellationToken ct = default)
        => _api.PostAsync<LoginResponse>("auth/refresh", new { refresh_token = refreshToken }, ct);

    public Task ForgotPasswordAsync(string email, CancellationToken ct = default)
        => _api.PostAsync("auth/forgot-password", new { email }, ct);

    public Task VerifyResetCodeAsync(string email, string codigo, CancellationToken ct = default)
        => _api.PostAsync("auth/verify-reset-code", new { email, codigo }, ct);

    public Task ResetPasswordAsync(string email, string codigo, string novaSenha, CancellationToken ct = default)
        => _api.PostAsync("auth/reset-password", new { email, codigo, nova_senha = novaSenha }, ct);

    public Task LogoutAsync(string refreshToken, CancellationToken ct = default)
        => _api.PostAsync("auth/logout", new { refresh_token = refreshToken }, ct);
}
