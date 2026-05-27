using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Withdrawals;

public interface IWithdrawalService
{
    /// <summary>
    /// GET /admin/withdrawals/pending — lista saques pendentes (SOLICITADO ou EM_PROCESSAMENTO).
    /// Nota: a API atual não expõe endpoint admin pra processar saques (apenas listar).
    /// </summary>
    Task<PagedResult<WithdrawalListItem>> ListPendingAsync(WithdrawalListFilter filter, CancellationToken ct = default);
}
