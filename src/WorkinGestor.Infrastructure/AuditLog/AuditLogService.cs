using WorkinGestor.Application.AuditLog;
using WorkinGestor.Application.Common;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.AuditLog;

internal sealed class AuditLogService : IAuditLogService
{
    private readonly WorkinApiClient _api;
    public AuditLogService(WorkinApiClient api) => _api = api;

    public Task<PagedResult<AuditLogItem>> ListAsync(AuditLogFilter filter, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={filter.Limit}" };
        if (!string.IsNullOrEmpty(filter.Cursor))
            query.Add($"cursor={Uri.EscapeDataString(filter.Cursor)}");
        if (!string.IsNullOrEmpty(filter.Entidade))
            query.Add($"entidade={Uri.EscapeDataString(filter.Entidade)}");
        if (!string.IsNullOrEmpty(filter.Acao))
            query.Add($"acao={Uri.EscapeDataString(filter.Acao)}");

        return _api.GetPagedAsync<AuditLogItem>("admin/audit-logs?" + string.Join("&", query), ct);
    }
}
