using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Wallets;

/// <summary>
/// Carteiras dos usuários para conciliação (somente leitura).
/// </summary>
public interface IWalletAdminService
{
    /// <summary>GET /api/v1/admin/wallets — requer token de admin.</summary>
    Task<PagedResult<WalletListItem>> ListAsync(WalletListFilter filter, CancellationToken ct = default);

    /// <summary>GET /api/v1/admin/wallets/summary — totais da plataforma.</summary>
    Task<WalletSummary> GetSummaryAsync(CancellationToken ct = default);

    /// <summary>GET /api/v1/admin/wallets/{id}/statement — extrato de uma carteira.</summary>
    Task<PagedResult<WalletMovement>> GetStatementAsync(string walletId, int limit = 20, string? cursor = null, CancellationToken ct = default);
}
