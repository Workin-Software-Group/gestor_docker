using WorkinGestor.Application.Common;
using WorkinGestor.Application.Reviews;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Reviews;

internal sealed class ReviewAdminService : IReviewAdminService
{
    private readonly WorkinApiClient _api;
    public ReviewAdminService(WorkinApiClient api) => _api = api;

    public Task<PagedResult<ReviewListItem>> ListAsync(ReviewListFilter filter, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={filter.Limit}" };
        if (!string.IsNullOrEmpty(filter.Tipo))
            query.Add($"tipo_avaliacao={Uri.EscapeDataString(filter.Tipo)}");
        if (filter.NotaMax is not null)
            query.Add($"nota_max={filter.NotaMax}");
        if (!string.IsNullOrEmpty(filter.Cursor))
            query.Add($"cursor={Uri.EscapeDataString(filter.Cursor)}");

        return _api.GetPagedAsync<ReviewListItem>("admin/reviews?" + string.Join("&", query), ct);
    }
}
