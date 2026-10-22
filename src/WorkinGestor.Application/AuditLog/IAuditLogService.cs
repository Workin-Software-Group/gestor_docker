using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.AuditLog;

/// <summary>GET /admin/audit-logs — histórico de ações administrativas (auditoria).</summary>
public interface IAuditLogService
{
    Task<PagedResult<AuditLogItem>> ListAsync(AuditLogFilter filter, CancellationToken ct = default);
}
