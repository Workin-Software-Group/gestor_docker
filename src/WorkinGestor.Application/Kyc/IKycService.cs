using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Kyc;

public interface IKycService
{
    /// <summary>GET /admin/kyc/pending — lista verificações pendentes.</summary>
    Task<PagedResult<KycListItem>> ListPendingAsync(KycListFilter filter, CancellationToken ct = default);

    /// <summary>PATCH /kyc/{id}/approve — aprova a verificação e marca o usuário como verificado.</summary>
    Task ApproveAsync(string kycId, CancellationToken ct = default);

    /// <summary>PATCH /kyc/{id}/reject — recusa a verificação com motivo obrigatório.</summary>
    Task RejectAsync(string kycId, string motivo, CancellationToken ct = default);
}
