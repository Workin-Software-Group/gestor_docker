using WorkinGestor.Application.Auth;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Auth;

internal sealed class AuthService : IAuthService
{
    private readonly WorkinApiClient _api;

    public AuthService(WorkinApiClient api)
    {
        _api = api;
    }

    public Task<LoginResponse> LoginAsync(string email, string senha, CancellationToken ct = default)
    {
        var body = new LoginRequest { Email = email, Senha = senha };
        return _api.PostAsync<LoginResponse>("/auth/login", body, ct);
    }

    public Task<LoginResponse> RefreshAsync(string refreshToken, CancellationToken ct = default)
    {
        var body = new RefreshRequest { RefreshToken = refreshToken };
        return _api.PostAsync<LoginResponse>("/auth/refresh", body, ct);
    }

    public Task LogoutAsync(string refreshToken, CancellationToken ct = default)
    {
        var body = new LogoutRequest { RefreshToken = refreshToken };
        return _api.PostAsync("/auth/logout", body, ct);
    }

    public Task ForgotPasswordAsync(string email, CancellationToken ct = default)
    {
        return _api.PostAsync("/auth/forgot-password", new { email }, ct);
    }
}
