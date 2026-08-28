using WorkinGestor.Application.Common;
using WorkinGestor.Application.Orders;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Orders;

internal sealed class ProviderOrdersService : IProviderOrdersService
{
    private readonly WorkinApiClient _api;
    public ProviderOrdersService(WorkinApiClient api) => _api = api;

    public Task<PagedResult<ProviderOrderItem>> ListMineAsync(string? status, int limit = 20, string? cursor = null, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={limit}" };
        if (!string.IsNullOrEmpty(status)) query.Add($"status={Uri.EscapeDataString(status)}");
        if (!string.IsNullOrEmpty(cursor)) query.Add($"cursor={Uri.EscapeDataString(cursor)}");

        return _api.GetPagedAsync<ProviderOrderItem>("orders?" + string.Join("&", query), ct);
    }

    public Task ScheduleAsync(string orderId, DateTime dataAgendada, CancellationToken ct = default)
        => _api.PatchAsync<object>($"orders/{Uri.EscapeDataString(orderId)}/schedule", new
        {
            data_agendada = dataAgendada.ToString("yyyy-MM-ddTHH:mm:ss"),
        }, ct);

    public Task StartAsync(string orderId, CancellationToken ct = default)
        => _api.PatchAsync<object>($"orders/{Uri.EscapeDataString(orderId)}/start", null, ct);

    public Task CompleteAsync(string orderId, CancellationToken ct = default)
        => _api.PatchAsync<object>($"orders/{Uri.EscapeDataString(orderId)}/complete", null, ct);
}
