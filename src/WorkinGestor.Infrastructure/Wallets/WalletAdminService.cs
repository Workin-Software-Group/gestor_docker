using WorkinGestor.Application.Common;
using WorkinGestor.Application.Wallets;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Wallets;

internal sealed class WalletAdminService : IWalletAdminService
{
    private readonly WorkinApiClient _api;
    public WalletAdminService(WorkinApiClient api) => _api = api;

    public Task<PagedResult<WalletListItem>> ListAsync(WalletListFilter filter, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={filter.Limit}" };
        if (!string.IsNullOrWhiteSpace(filter.Search))
            query.Add($"search={Uri.EscapeDataString(filter.Search.Trim())}");
        if (!string.IsNullOrEmpty(filter.TipoUsuario))
            query.Add($"tipo_usuario={Uri.EscapeDataString(filter.TipoUsuario)}");
        if (filter.ComSaldo is not null)
            query.Add($"com_saldo={(filter.ComSaldo.Value ? "true" : "false")}");
        if (!string.IsNullOrEmpty(filter.Cursor))
            query.Add($"cursor={Uri.EscapeDataString(filter.Cursor)}");

        return _api.GetPagedAsync<WalletListItem>("admin/wallets?" + string.Join("&", query), ct);
    }

    public Task<WalletSummary> GetSummaryAsync(CancellationToken ct = default)
        => _api.GetAsync<WalletSummary>("admin/wallets/summary", ct);

    public Task<PagedResult<WalletMovement>> GetStatementAsync(string walletId, int limit = 20, string? cursor = null, CancellationToken ct = default)
    {
        var path = $"admin/wallets/{Uri.EscapeDataString(walletId)}/statement?limit={limit}";
        if (!string.IsNullOrEmpty(cursor)) path += $"&cursor={Uri.EscapeDataString(cursor)}";
        return _api.GetPagedAsync<WalletMovement>(path, ct);
    }
}
