using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Certificates;

/// <summary>Fila de certificados de serviço (api_backend: routers/admin/certificados.py).</summary>
public interface ICertificateAdminService
{
    /// <summary>GET /admin/certificados — mais recentes primeiro, sem o link do arquivo.</summary>
    Task<PagedResult<CertificateItem>> ListAsync(CertificateFilter filter, CancellationToken ct = default);

    /// <summary>GET /admin/certificados/{id} — traz o link assinado do arquivo. Registra visualização na auditoria.</summary>
    Task<CertificateItem> GetAsync(string certificateId, CancellationToken ct = default);

    /// <summary>
    /// PATCH /admin/certificados/{id}/approve — só PENDENTE. O aprovado anterior da mesma categoria
    /// vira SUBSTITUIDO e o prestador é notificado.
    /// </summary>
    Task<CertificateItem> ApproveAsync(string certificateId, CancellationToken ct = default);

    /// <summary>PATCH /admin/certificados/{id}/reject — só PENDENTE; motivo com 3+ caracteres vai na notificação.</summary>
    Task<CertificateItem> RejectAsync(string certificateId, string motivo, CancellationToken ct = default);
}
