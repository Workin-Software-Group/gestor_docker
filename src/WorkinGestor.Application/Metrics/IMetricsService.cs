namespace WorkinGestor.Application.Metrics;

/// <summary>
/// Serviço de métricas do painel admin.
/// </summary>
public interface IMetricsService
{
    /// <summary>GET /api/v1/admin/metrics — requer token de admin.</summary>
    Task<DashboardMetrics> GetDashboardAsync(CancellationToken ct = default);
}
