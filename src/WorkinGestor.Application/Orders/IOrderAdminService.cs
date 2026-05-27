using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Orders;

public interface IOrderAdminService
{
    Task<PagedResult<OrderListItem>> ListAsync(OrderListFilter filter, CancellationToken ct = default);
}
