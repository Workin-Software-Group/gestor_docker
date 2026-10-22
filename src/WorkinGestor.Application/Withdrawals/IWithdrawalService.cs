using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Withdrawals;

public interface IWithdrawalService
{
    /// <summary>GET /admin/withdrawals — histórico completo, com filtro opcional por status.</summary>
    Task<PagedResult<WithdrawalListItem>> ListAsync(WithdrawalListFilter filter, CancellationToken ct = default);

    /// <summary>
    /// PATCH /admin/withdrawals/{id}/approve — SOLICITADO → EM_PROCESSAMENTO. Recusado pela API se a
    /// conta bancária do saque estiver bloqueada ou não existir mais.
    /// </summary>
    Task<WithdrawalListItem> ApproveAsync(string withdrawalId, string motivo, CancellationToken ct = default);

    /// <summary>
    /// PATCH /admin/withdrawals/{id}/complete — EM_PROCESSAMENTO → CONCLUIDO, com o código da
    /// transferência feita (obrigatório).
    /// </summary>
    Task<WithdrawalListItem> CompleteAsync(
        string withdrawalId, string codigoTransferencia, string? motivo, CancellationToken ct = default);

    /// <summary>
    /// PATCH /admin/withdrawals/{id}/reject — saque pendente → FALHOU ou CANCELADO. A API devolve o
    /// valor para a carteira do usuário automaticamente.
    /// </summary>
    Task<WithdrawalListItem> RejectAsync(
        string withdrawalId, string status, string motivo, CancellationToken ct = default);
}
