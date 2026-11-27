using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Payments;

public interface IPaymentAdminService
{
    /// <summary>GET /admin/payments — cobranças Pix, mais recentes primeiro, com filtro por status e OS.</summary>
    Task<PagedResult<PaymentItem>> ListAsync(PaymentListFilter filter, CancellationToken ct = default);

    /// <summary>GET /admin/payments/{id} — inclui o último aviso cru do Mercado Pago.</summary>
    Task<PaymentItem> GetAsync(string paymentId, CancellationToken ct = default);

    /// <summary>
    /// POST /admin/payments/{id}/sync — reconsulta a cobrança no Mercado Pago (para quando o webhook
    /// se perdeu). Se o Pix estiver pago, a própria API confirma a OS. Fica registrado na auditoria.
    /// </summary>
    Task<PaymentSyncResult> SyncAsync(string paymentId, CancellationToken ct = default);
}
