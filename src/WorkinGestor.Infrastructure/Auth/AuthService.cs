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

    public async Task<AdminProbeResult> ProbeAdminAsync(string accessToken, CancellationToken ct = default)
    {
        // SendRawAsync em vez de GetAsync: um 403 aqui é resposta esperada, não sessão expirada —
        // não pode disparar o OnUnauthorized do WorkinApiClient.
        using (var response = await SendProbeAsync("admin/metrics", accessToken, ct))
        {
            if (response.IsSuccessStatusCode)
            {
                var envelope = await response.Content.ReadFromJsonAsync<ApiResponse<DashboardMetrics>>(WorkinApiClient.JsonOptions, ct);
                return new AdminProbeResult(true, envelope?.Data ?? new DashboardMetrics());
            }
            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                return new AdminProbeResult(false, null);
            if ((int)response.StatusCode < 500) throw ProbeError(response.StatusCode);
        }

        // /admin/metrics quebrou na API (5xx): a permissão de admin é checada antes da consulta,
        // então outra rota de admin responde a mesma pergunta. O Dashboard mostra o erro das métricas.
        using var fallback = await SendProbeAsync("admin/users?limit=1", accessToken, ct);
        if (fallback.IsSuccessStatusCode) return new AdminProbeResult(true, null);
        if (fallback.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            return new AdminProbeResult(false, null);
        throw ProbeError(fallback.StatusCode);
    }

    private Task<HttpResponseMessage> SendProbeAsync(string path, string accessToken, CancellationToken ct)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return _api.SendRawAsync(request, ct);
    }

    private static ApiException ProbeError(HttpStatusCode status) =>
        new(status, "HTTP_ERROR", $"Não foi possível verificar a permissão de administrador (HTTP {(int)status}).");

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
