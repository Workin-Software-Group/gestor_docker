using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Moderation;

/// <summary>Moderação de foto de perfil e capa do prestador (api_backend: routers/admin/moderation.py).</summary>
public interface IPhotoReviewService
{
    /// <summary>GET /admin/photo-reviews — mais recentes primeiro.</summary>
    Task<PagedResult<PhotoReviewItem>> ListAsync(PhotoReviewFilter filter, CancellationToken ct = default);

    /// <summary>PATCH /admin/photo-reviews/{id}/approve — mantém a foto.</summary>
    Task<PhotoReviewItem> ApproveAsync(string reviewId, CancellationToken ct = default);

    /// <summary>
    /// PATCH /admin/photo-reviews/{id}/reject — remove a foto (se ainda for a publicada), apaga o
    /// arquivo e avisa o usuário com o motivo. Registrado na auditoria.
    /// </summary>
    Task<PhotoReviewItem> RejectAsync(string reviewId, string motivo, CancellationToken ct = default);
}
