using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Withdrawals;

public interface IWithdrawalService
{
    /// <summary>GET /admin/withdrawals — histórico completo, com filtro opcional por status.</summary>
    Task<PagedResult<WithdrawalListItem>> ListAsync(WithdrawalListFilter filter, CancellationToken ct = default);

    /// <summary>
    /// PATCH /admin/withdrawals/{id}/process — marca um saque como concluído (com código de
    /// transferência) ou falho (com motivo — o valor é estornado automaticamente na carteira).
    /// </summary>
    Task<WithdrawalListItem> ProcessAsync(
        string withdrawalId, string status, string? codigoTransferencia, string? motivoFalha,
        CancellationToken ct = default);
}
