using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Portfolio;

/// <summary>
/// Moderação do portfólio dos prestadores. A API não tem listagem admin de portfólio: a busca usa
/// a listagem pública de prestadores (que traz o prestador_id) e a galeria a rota pública; só a
/// remoção é administrativa.
/// </summary>
public interface IPortfolioAdminService
{
    /// <summary>GET /api/v1/providers — prestadores, com busca por q.</summary>
    Task<PagedResult<PortfolioProvider>> ListProvidersAsync(PortfolioProviderFilter filter, CancellationToken ct = default);

    /// <summary>GET /api/v1/portfolio/{prestador_id} — mídias do prestador, das mais novas às mais antigas.</summary>
    Task<IReadOnlyList<PortfolioMedia>> GetMediaAsync(string prestadorId, CancellationToken ct = default);

    /// <summary>DELETE /api/v1/admin/portfolio/{midia_id}?motivo= — requer token de admin; o motivo vai para a auditoria.</summary>
    Task RemoveAsync(string midiaId, string motivo, CancellationToken ct = default);
}
