using WorkinGestor.Application.Common;
using WorkinGestor.Application.Requests;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Requests;

internal sealed class RequestAdminService : IRequestAdminService
{
    private readonly WorkinApiClient _api;
    public RequestAdminService(WorkinApiClient api) => _api = api;

    public Task<PagedResult<RequestListItem>> ListAsync(RequestListFilter filter, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={filter.Limit}" };
        if (!string.IsNullOrEmpty(filter.Status))
            query.Add($"status={Uri.EscapeDataString(filter.Status)}");
        if (!string.IsNullOrEmpty(filter.Cursor))
            query.Add($"cursor={Uri.EscapeDataString(filter.Cursor)}");

        return _api.GetPagedAsync<RequestListItem>("admin/requests?" + string.Join("&", query), ct);
    }

    public Task CancelAsync(string requestId, string motivo, CancellationToken ct = default)
        => _api.PatchAsync<object>($"admin/requests/{Uri.EscapeDataString(requestId)}/cancel", new { motivo }, ct);
}
