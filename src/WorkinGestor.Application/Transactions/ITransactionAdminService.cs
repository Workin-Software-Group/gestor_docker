using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Transactions;

public interface ITransactionAdminService
{
    Task<PagedResult<TransactionListItem>> ListAsync(TransactionListFilter filter, CancellationToken ct = default);
}
