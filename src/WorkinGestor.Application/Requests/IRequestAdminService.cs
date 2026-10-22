using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Requests;

/// <summary>Visão administrativa do funil de solicitações (antes de virarem Ordem de Serviço).</summary>
public interface IRequestAdminService
{
    /// <summary>GET /admin/requests — lista paginada com filtro opcional de status.</summary>
    Task<PagedResult<RequestListItem>> ListAsync(RequestListFilter filter, CancellationToken ct = default);

    /// <summary>PATCH /admin/requests/{id}/cancel — cancela uma solicitação travada.</summary>
    Task CancelAsync(string requestId, string motivo, CancellationToken ct = default);
}
