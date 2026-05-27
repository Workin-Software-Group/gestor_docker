using WorkinGestor.Application.Common;
using WorkinGestor.Application.Wallet;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Wallet;

internal sealed class WalletService : IWalletService
{
    private readonly WorkinApiClient _api;
    public WalletService(WorkinApiClient api) => _api = api;

    public Task<WalletBalance> GetBalanceAsync(CancellationToken ct = default)
        => _api.GetAsync<WalletBalance>("wallet", ct);

    public Task<PagedResult<WalletMovement>> GetStatementAsync(int limit = 20, string? cursor = null, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={limit}" };
        if (!string.IsNullOrEmpty(cursor)) query.Add($"cursor={Uri.EscapeDataString(cursor)}");
        return _api.GetPagedAsync<WalletMovement>("wallet/statement?" + string.Join("&", query), ct);
    }
}
