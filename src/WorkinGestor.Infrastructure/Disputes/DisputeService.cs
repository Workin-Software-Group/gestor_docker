using WorkinGestor.Application.Common;
using WorkinGestor.Application.Disputes;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Disputes;

internal sealed class DisputeService : IDisputeService
{
    private readonly WorkinApiClient _api;
    public DisputeService(WorkinApiClient api) => _api = api;

    public Task<PagedResult<DisputeListItem>> ListAsync(DisputeListFilter filter, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={filter.Limit}" };
        if (!string.IsNullOrEmpty(filter.Status))
            query.Add($"status={Uri.EscapeDataString(filter.Status)}");
        if (!string.IsNullOrEmpty(filter.Cursor))
            query.Add($"cursor={Uri.EscapeDataString(filter.Cursor)}");

        return _api.GetPagedAsync<DisputeListItem>("admin/disputes?" + string.Join("&", query), ct);
    }

    public Task ResolveAsync(
        string disputeId,
        string resolucao,
        decimal? percentualCliente,
        string? observacao,
        string destinoReembolso = "GATEWAY",
        CancellationToken ct = default)
    {
        var body = new
        {
            resolucao,
            percentual_cliente = percentualCliente,
            observacao,
            destino_reembolso = destinoReembolso,
        };
        return _api.PatchAsync<object>(
            $"disputes/{Uri.EscapeDataString(disputeId)}/resolve",
            body,
            ct);
    }
}
