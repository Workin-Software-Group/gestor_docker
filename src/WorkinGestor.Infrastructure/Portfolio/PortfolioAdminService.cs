using WorkinGestor.Application.Common;
using WorkinGestor.Application.Portfolio;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Portfolio;

internal sealed class PortfolioAdminService : IPortfolioAdminService
{
    private readonly WorkinApiClient _api;
    public PortfolioAdminService(WorkinApiClient api) => _api = api;

    public Task<PagedResult<PortfolioProvider>> ListProvidersAsync(PortfolioProviderFilter filter, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={filter.Limit}" };
        if (!string.IsNullOrWhiteSpace(filter.Search))
            query.Add($"q={Uri.EscapeDataString(filter.Search.Trim())}");
        if (!string.IsNullOrEmpty(filter.Cursor))
            query.Add($"cursor={Uri.EscapeDataString(filter.Cursor)}");

        return _api.GetPagedAsync<PortfolioProvider>("providers?" + string.Join("&", query), ct);
    }

    public async Task<IReadOnlyList<PortfolioMedia>> GetMediaAsync(string prestadorId, CancellationToken ct = default)
    {
        var items = await _api.GetAsync<List<PortfolioMedia>?>($"portfolio/{Uri.EscapeDataString(prestadorId)}", ct);
        if (items is null) return new List<PortfolioMedia>();
        // A URL vai pra href/src na tela: descarta esquemas que não sejam http(s) (ex.: javascript:).
        foreach (var m in items) m.Url = SafeUrl.HttpOnly(m.Url) ?? string.Empty;
        return items;
    }

    public Task RemoveAsync(string midiaId, string motivo, CancellationToken ct = default) =>
        _api.DeleteAsync($"admin/portfolio/{Uri.EscapeDataString(midiaId)}?motivo={Uri.EscapeDataString(motivo)}", ct);
}
