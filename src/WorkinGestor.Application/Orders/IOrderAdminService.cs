using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Orders;

public interface IOrderAdminService
{
    Task<PagedResult<OrderListItem>> ListAsync(OrderListFilter filter, CancellationToken ct = default);

    /// <summary>GET /admin/orders/{id}.</summary>
    Task<OrderListItem> GetAsync(string orderId, CancellationToken ct = default);

    /// <summary>
    /// PATCH /admin/orders/{id}/status — força o status da OS, com motivo (mín. 3 caracteres).
    /// Saindo de AGUARDANDO_PAGAMENTO para AGENDADO, a API roda o mesmo fluxo de pagamento
    /// confirmado (notifica o prestador, garante o chat). Registrado na auditoria.
    /// </summary>
    Task<OrderListItem> ForceStatusAsync(string orderId, string status, string motivo, CancellationToken ct = default);
}
