using WorkinGestor.Application.Common;
using WorkinGestor.Application.Moderation;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Moderation;

internal sealed class PhotoReviewService : IPhotoReviewService
{
    private readonly WorkinApiClient _api;
    public PhotoReviewService(WorkinApiClient api) => _api = api;

    public async Task<PagedResult<PhotoReviewItem>> ListAsync(PhotoReviewFilter filter, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={filter.Limit}" };
        if (!string.IsNullOrEmpty(filter.Status))
            query.Add($"status={Uri.EscapeDataString(filter.Status)}");
        if (!string.IsNullOrEmpty(filter.Tipo))
            query.Add($"tipo={Uri.EscapeDataString(filter.Tipo)}");
        if (!string.IsNullOrEmpty(filter.Cursor))
            query.Add($"cursor={Uri.EscapeDataString(filter.Cursor)}");

        var page = await _api.GetPagedAsync<PhotoReviewItem>("admin/photo-reviews?" + string.Join("&", query), ct);
        foreach (var item in page.Items) Sanitize(item);
        return page;
    }

    public async Task<PhotoReviewItem> ApproveAsync(string reviewId, CancellationToken ct = default)
        => Sanitize(await _api.PatchAsync<PhotoReviewItem>(
            $"admin/photo-reviews/{Uri.EscapeDataString(reviewId)}/approve", new { }, ct));

    public async Task<PhotoReviewItem> RejectAsync(string reviewId, string motivo, CancellationToken ct = default)
        => Sanitize(await _api.PatchAsync<PhotoReviewItem>(
            $"admin/photo-reviews/{Uri.EscapeDataString(reviewId)}/reject", new { motivo }, ct));

    // A URL é enviada pelo app do usuário e vai para src/href na tela: só http(s) passa.
    private static PhotoReviewItem Sanitize(PhotoReviewItem item)
    {
        item.Url = SafeUrl.HttpOnly(item.Url);
        return item;
    }
}
