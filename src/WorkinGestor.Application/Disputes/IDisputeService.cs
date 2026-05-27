using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Disputes;

public interface IDisputeService
{
    Task<PagedResult<DisputeListItem>> ListAsync(DisputeListFilter filter, CancellationToken ct = default);

    /// <summary>
    /// PATCH /disputes/{id}/resolve. Para DIVIDIDO, <paramref name="percentualCliente"/> é obrigatório (0-100).
    /// </summary>
    Task ResolveAsync(
        string disputeId,
        string resolucao,
        decimal? percentualCliente,
        string? observacao,
        CancellationToken ct = default);
}
