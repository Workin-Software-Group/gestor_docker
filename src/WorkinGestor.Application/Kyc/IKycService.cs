using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Kyc;

public interface IKycService
{
    /// <summary>
    /// POST /auth/login na API do KYC, quando ela é separada (KycBaseUrl), pra obter um token
    /// emitido por ela. Sem API separada não faz nada.
    /// </summary>
    Task SignInAsync(string email, string senha, CancellationToken ct = default);

    /// <summary>GET /admin/kyc/pending — lista verificações pendentes.</summary>
    Task<PagedResult<KycListItem>> ListPendingAsync(KycListFilter filter, CancellationToken ct = default);

    /// <summary>GET /kyc/{id} — detalhe da verificação, com signed URLs do documento e da selfie.</summary>
    Task<KycDetail> GetByIdAsync(string kycId, CancellationToken ct = default);

    /// <summary>PATCH /kyc/{id}/approve — aprova a verificação e marca o usuário como verificado.</summary>
    Task ApproveAsync(string kycId, CancellationToken ct = default);

    /// <summary>PATCH /kyc/{id}/reject — recusa a verificação com motivo obrigatório.</summary>
    Task RejectAsync(string kycId, string motivo, CancellationToken ct = default);
}
