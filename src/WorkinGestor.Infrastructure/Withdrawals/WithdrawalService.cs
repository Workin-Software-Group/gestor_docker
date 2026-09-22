using WorkinGestor.Application.Common;
using WorkinGestor.Application.Withdrawals;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Withdrawals;

internal sealed class WithdrawalService : IWithdrawalService
{
    private readonly WorkinApiClient _api;
    public WithdrawalService(WorkinApiClient api) => _api = api;

    public Task<PagedResult<WithdrawalListItem>> ListAsync(WithdrawalListFilter filter, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={filter.Limit}" };
        if (!string.IsNullOrEmpty(filter.Cursor))
            query.Add($"cursor={Uri.EscapeDataString(filter.Cursor)}");
        if (!string.IsNullOrEmpty(filter.Status))
            query.Add($"status={Uri.EscapeDataString(filter.Status)}");

        return _api.GetPagedAsync<WithdrawalListItem>("admin/withdrawals?" + string.Join("&", query), ct);
    }

    public Task<WithdrawalListItem> ProcessAsync(
        string withdrawalId, string status, string? codigoTransferencia, string? motivoFalha,
        CancellationToken ct = default)
        => _api.PatchAsync<WithdrawalListItem>(
            $"admin/withdrawals/{Uri.EscapeDataString(withdrawalId)}/process",
            new { status, codigo_transferencia = codigoTransferencia, motivo_falha = motivoFalha },
            ct);
}
