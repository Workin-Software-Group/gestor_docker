using WorkinGestor.Application.Common;
using WorkinGestor.Application.Orders;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Orders;

internal sealed class OrderAdminService : IOrderAdminService
{
    private readonly WorkinApiClient _api;
    public OrderAdminService(WorkinApiClient api) => _api = api;

    public Task<PagedResult<OrderListItem>> ListAsync(OrderListFilter filter, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={filter.Limit}" };
        if (!string.IsNullOrEmpty(filter.Status))
            query.Add($"status={Uri.EscapeDataString(filter.Status)}");
        if (!string.IsNullOrWhiteSpace(filter.CodigoOs))
            query.Add($"codigo_os={Uri.EscapeDataString(filter.CodigoOs.Trim())}");
        if (!string.IsNullOrEmpty(filter.Cursor))
            query.Add($"cursor={Uri.EscapeDataString(filter.Cursor)}");

        return _api.GetPagedAsync<OrderListItem>("admin/orders?" + string.Join("&", query), ct);
    }

    public Task<OrderListItem> GetAsync(string orderId, CancellationToken ct = default)
        => _api.GetAsync<OrderListItem>($"admin/orders/{Uri.EscapeDataString(orderId)}", ct);

    public Task<OrderListItem> ForceStatusAsync(string orderId, string status, string motivo, CancellationToken ct = default)
        => _api.PatchAsync<OrderListItem>(
            $"admin/orders/{Uri.EscapeDataString(orderId)}/status",
            new { status, motivo },
            ct);
}
