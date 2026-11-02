using WorkinGestor.Application.Common;
using WorkinGestor.Application.Reports;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Reports;

internal sealed class ReportService : IReportService
{
    private readonly WorkinApiClient _api;
    public ReportService(WorkinApiClient api) => _api = api;

    public Task<PagedResult<ReportListItem>> ListAsync(ReportListFilter filter, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={filter.Limit}" };
        if (!string.IsNullOrEmpty(filter.Status))
            query.Add($"status={Uri.EscapeDataString(filter.Status)}");
        if (!string.IsNullOrEmpty(filter.Motivo))
            query.Add($"motivo={Uri.EscapeDataString(filter.Motivo)}");
        if (!string.IsNullOrEmpty(filter.PrestadorId))
            query.Add($"prestador_id={Uri.EscapeDataString(filter.PrestadorId)}");
        if (!string.IsNullOrEmpty(filter.Cursor))
            query.Add($"cursor={Uri.EscapeDataString(filter.Cursor)}");

        return _api.GetPagedAsync<ReportListItem>("admin/reports?" + string.Join("&", query), ct);
    }

    public Task ResolveAsync(
        string reportId,
        string decisao,
        string? observacao,
        bool suspenderPrestador,
        CancellationToken ct = default)
    {
        var body = new
        {
            decisao,
            observacao,
            suspender_prestador = suspenderPrestador,
        };
        return _api.PatchAsync<object>(
            $"admin/reports/{Uri.EscapeDataString(reportId)}/resolve",
            body,
            ct);
    }
}
