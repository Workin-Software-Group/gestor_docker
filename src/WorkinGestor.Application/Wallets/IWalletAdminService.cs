using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Wallets;

/// <summary>
/// Carteira de um usuário para conciliação (somente leitura). A API atual não lista mais todas as
/// carteiras nem tem totais da plataforma: a consulta é sempre por usuário.
/// </summary>
public interface IWalletAdminService
{
    /// <summary>
    /// GET /api/v1/admin/wallets/{usuario_id} — saldo da carteira e uma página do extrato.
    /// 404 (ApiException) quando o usuário ainda não tem carteira.
    /// </summary>
    Task<WalletDetail> GetByUserAsync(string usuarioId, int limit = 20, string? cursor = null, CancellationToken ct = default);
}
