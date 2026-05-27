using WorkinGestor.Application.Common;
using WorkinGestor.Application.Transactions;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Transactions;

internal sealed class TransactionAdminService : ITransactionAdminService
{
    private readonly WorkinApiClient _api;
    public TransactionAdminService(WorkinApiClient api) => _api = api;

    public Task<PagedResult<TransactionListItem>> ListAsync(TransactionListFilter filter, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={filter.Limit}" };
        if (!string.IsNullOrEmpty(filter.Tipo))
            query.Add($"tipo={Uri.EscapeDataString(filter.Tipo)}");
        if (!string.IsNullOrEmpty(filter.Status))
            query.Add($"status={Uri.EscapeDataString(filter.Status)}");
        if (!string.IsNullOrEmpty(filter.Cursor))
            query.Add($"cursor={Uri.EscapeDataString(filter.Cursor)}");

        return _api.GetPagedAsync<TransactionListItem>("admin/transactions?" + string.Join("&", query), ct);
    }
}
