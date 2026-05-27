using WorkinGestor.Application.Common;
using WorkinGestor.Application.Withdrawals;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Withdrawals;

internal sealed class WithdrawalService : IWithdrawalService
{
    private readonly WorkinApiClient _api;
    public WithdrawalService(WorkinApiClient api) => _api = api;

    public Task<PagedResult<WithdrawalListItem>> ListPendingAsync(WithdrawalListFilter filter, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={filter.Limit}" };
        if (!string.IsNullOrEmpty(filter.Cursor))
            query.Add($"cursor={Uri.EscapeDataString(filter.Cursor)}");

        return _api.GetPagedAsync<WithdrawalListItem>("admin/withdrawals/pending?" + string.Join("&", query), ct);
    }
}
