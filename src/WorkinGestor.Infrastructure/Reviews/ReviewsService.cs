using WorkinGestor.Application.Common;
using WorkinGestor.Application.Providers;
using WorkinGestor.Application.Reviews;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Reviews;

internal sealed class ReviewsService : IReviewsService
{
    private readonly WorkinApiClient _api;
    private readonly IProviderProfileService _profile;

    public ReviewsService(WorkinApiClient api, IProviderProfileService profile)
    {
        _api = api;
        _profile = profile;
    }

    public async Task<PagedResult<ReviewItem>> ListMineAsync(int limit = 20, string? cursor = null, CancellationToken ct = default)
    {
        var me = await _profile.GetMyProfileAsync(ct);
        var query = new List<string> { $"limit={limit}" };
        if (!string.IsNullOrEmpty(cursor)) query.Add($"cursor={Uri.EscapeDataString(cursor)}");

        return await _api.GetPagedAsync<ReviewItem>(
            $"reviews/provider/{Uri.EscapeDataString(me.Id)}?" + string.Join("&", query), ct);
    }
}
