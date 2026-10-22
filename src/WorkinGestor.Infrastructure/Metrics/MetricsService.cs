using WorkinGestor.Application.Metrics;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Metrics;

internal sealed class MetricsService : IMetricsService
{
    // Cada consulta à API leva ~1 s; as métricas buscadas na sondagem de admin do login servem
    // para o primeiro carregamento do Dashboard logo em seguida, em vez de pedir tudo de novo.
    private static readonly TimeSpan PrimedTtl = TimeSpan.FromSeconds(30);

    private readonly WorkinApiClient _api;
    private DashboardMetrics? _primed;
    private DateTime _primedAt;

    public MetricsService(WorkinApiClient api)
    {
        _api = api;
    }

    /// <summary>Guarda métricas já buscadas para a próxima chamada (uso único).</summary>
    internal void Prime(DashboardMetrics metrics)
    {
        _primed = metrics;
        _primedAt = DateTime.UtcNow;
    }

    public Task<DashboardMetrics> GetDashboardAsync(CancellationToken ct = default)
    {
        var primed = _primed;
        _primed = null;
        if (primed is not null && DateTime.UtcNow - _primedAt < PrimedTtl)
            return Task.FromResult(primed);

        return _api.GetAsync<DashboardMetrics>("/admin/metrics", ct);
    }
}
