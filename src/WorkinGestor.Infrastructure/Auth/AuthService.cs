using System.Net;
using System.Net.Http.Headers;
using WorkinGestor.Application.Auth;
using System.Net.Http.Json;
using WorkinGestor.Application.Common;
using WorkinGestor.Application.Metrics;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Auth;

internal sealed class AuthService : IAuthService
{
    private readonly WorkinApiClient _api;
    public AuthService(WorkinApiClient api) => _api = api;

    public Task<LoginResponse> LoginAsync(string email, string senha, CancellationToken ct = default)
        => _api.PostAsync<LoginResponse>("auth/login", new { email, senha }, ct);

    public async Task<DashboardMetrics?> ProbeAdminAsync(string accessToken, CancellationToken ct = default)
    {
        // SendRawAsync em vez de GetAsync: um 403 aqui é resposta esperada, não sessão expirada —
        // não pode disparar o OnUnauthorized do WorkinApiClient.
        using var request = new HttpRequestMessage(HttpMethod.Get, "admin/metrics");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        using var response = await _api.SendRawAsync(request, ct);

        if (response.IsSuccessStatusCode)
        {
            var envelope = await response.Content.ReadFromJsonAsync<ApiResponse<DashboardMetrics>>(WorkinApiClient.JsonOptions, ct);
            return envelope?.Data ?? new DashboardMetrics();
        }
        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden) return null;
        throw new ApiException(response.StatusCode, "HTTP_ERROR",
            $"Não foi possível verificar a permissão de administrador (HTTP {(int)response.StatusCode}).");
    }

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
