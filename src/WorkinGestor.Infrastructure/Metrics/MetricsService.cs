using WorkinGestor.Application.Metrics;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Metrics;

internal sealed class MetricsService : IMetricsService
{
    private readonly WorkinApiClient _api;

    public MetricsService(WorkinApiClient api)
    {
        _api = api;
    }

    public Task<DashboardMetrics> GetDashboardAsync(CancellationToken ct = default)
        => _api.GetAsync<DashboardMetrics>("/admin/metrics", ct);
}
