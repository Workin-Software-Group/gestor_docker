using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Reports;

public interface IReportService
{
    Task<PagedResult<ReportListItem>> ListAsync(ReportListFilter filter, CancellationToken ct = default);

    /// <summary>
    /// PATCH /admin/reports/{id}/resolve. <paramref name="decisao"/> é PROCEDENTE ou IMPROCEDENTE;
    /// <paramref name="suspenderPrestador"/> só faz sentido quando procedente.
    /// </summary>
    Task ResolveAsync(
        string reportId,
        string decisao,
        string? observacao,
        bool suspenderPrestador,
        CancellationToken ct = default);
}
