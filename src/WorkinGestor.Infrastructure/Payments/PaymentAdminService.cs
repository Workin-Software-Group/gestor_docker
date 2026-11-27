using WorkinGestor.Application.Common;
using WorkinGestor.Application.Payments;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Payments;

internal sealed class PaymentAdminService : IPaymentAdminService
{
    private readonly WorkinApiClient _api;
    public PaymentAdminService(WorkinApiClient api) => _api = api;

    public Task<PagedResult<PaymentItem>> ListAsync(PaymentListFilter filter, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={filter.Limit}" };
        if (!string.IsNullOrEmpty(filter.Status))
            query.Add($"status={Uri.EscapeDataString(filter.Status)}");
        if (!string.IsNullOrEmpty(filter.OrderId))
            query.Add($"order_id={Uri.EscapeDataString(filter.OrderId)}");
        if (!string.IsNullOrEmpty(filter.Cursor))
            query.Add($"cursor={Uri.EscapeDataString(filter.Cursor)}");

        return _api.GetPagedAsync<PaymentItem>("admin/payments?" + string.Join("&", query), ct);
    }

    public Task<PaymentItem> GetAsync(string paymentId, CancellationToken ct = default)
        => _api.GetAsync<PaymentItem>($"admin/payments/{Uri.EscapeDataString(paymentId)}", ct);

    public Task<PaymentSyncResult> SyncAsync(string paymentId, CancellationToken ct = default)
        => _api.PostAsync<PaymentSyncResult>($"admin/payments/{Uri.EscapeDataString(paymentId)}/sync", null, ct);
}
