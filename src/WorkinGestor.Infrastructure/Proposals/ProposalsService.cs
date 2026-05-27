using WorkinGestor.Application.Common;
using WorkinGestor.Application.Proposals;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Proposals;

internal sealed class ProposalsService : IProposalsService
{
    private readonly WorkinApiClient _api;
    public ProposalsService(WorkinApiClient api) => _api = api;

    public Task<PagedResult<ProposalListItem>> ListMineAsync(ProposalListFilter filter, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={filter.Limit}" };
        if (!string.IsNullOrEmpty(filter.Status))
            query.Add($"status={Uri.EscapeDataString(filter.Status)}");
        if (!string.IsNullOrEmpty(filter.Cursor))
            query.Add($"cursor={Uri.EscapeDataString(filter.Cursor)}");

        return _api.GetPagedAsync<ProposalListItem>("proposals?" + string.Join("&", query), ct);
    }
}
