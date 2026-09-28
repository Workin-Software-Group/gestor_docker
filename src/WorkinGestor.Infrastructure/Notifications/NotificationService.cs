using WorkinGestor.Application.Common;
using WorkinGestor.Application.Notifications;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Notifications;

internal sealed class NotificationService : INotificationService
{
    private readonly WorkinApiClient _api;
    public NotificationService(WorkinApiClient api) => _api = api;

    public Task<PagedResult<NotificationItem>> ListAsync(bool? lida = null, int limit = 20, string? cursor = null, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={limit}" };
        if (lida.HasValue) query.Add($"lida={(lida.Value ? "true" : "false")}");
        if (!string.IsNullOrEmpty(cursor)) query.Add($"cursor={Uri.EscapeDataString(cursor)}");

        return _api.GetPagedAsync<NotificationItem>("notifications?" + string.Join("&", query), ct);
    }

    public Task MarkReadAsync(string notificationId, CancellationToken ct = default)
        => _api.PatchAsync<object>($"notifications/{Uri.EscapeDataString(notificationId)}/read", null, ct);

    public Task MarkAllReadAsync(CancellationToken ct = default)
        => _api.PatchAsync<object>("notifications/read-all", null, ct);

    public Task DeleteAsync(string notificationId, CancellationToken ct = default)
        => _api.DeleteAsync($"notifications/{Uri.EscapeDataString(notificationId)}", ct);
}
