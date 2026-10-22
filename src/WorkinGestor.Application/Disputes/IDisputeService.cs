using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Disputes;

public interface IDisputeService
{
    Task<PagedResult<DisputeListItem>> ListAsync(DisputeListFilter filter, CancellationToken ct = default);

    /// <summary>
    /// PATCH /disputes/{id}/resolve. Para DIVIDIDO, <paramref name="percentualCliente"/> é obrigatório (0-100).
    /// A API movimenta o dinheiro na hora: a parte do cliente volta pelo <paramref name="destinoReembolso"/>
    /// (GATEWAY = estorno no meio de pagamento, CARTEIRA = crédito na carteira Workin).
    /// </summary>
    Task ResolveAsync(
        string disputeId,
        string resolucao,
        decimal? percentualCliente,
        string? observacao,
        string destinoReembolso = "GATEWAY",
        CancellationToken ct = default);
}
