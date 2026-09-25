using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Reviews;

/// <summary>
/// Avaliações da plataforma para moderação (somente leitura).
/// </summary>
public interface IReviewAdminService
{
    /// <summary>GET /api/v1/admin/reviews — requer token de admin.</summary>
    Task<PagedResult<ReviewListItem>> ListAsync(ReviewListFilter filter, CancellationToken ct = default);

    /// <summary>GET /api/v1/admin/reviews/summary — total, média, distribuição e negativas.</summary>
    Task<ReviewSummary> GetSummaryAsync(string? tipo = null, CancellationToken ct = default);
}
