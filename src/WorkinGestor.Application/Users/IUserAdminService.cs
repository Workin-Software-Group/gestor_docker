using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Users;

/// <summary>
/// Serviço administrativo de usuários — consome GET/PATCH /admin/users[/{id}/activate].
/// Implementação concreta em Infrastructure/Users/UserAdminService.cs.
/// </summary>
public interface IUserAdminService
{
    /// <summary>GET /admin/users — lista paginada com filtros opcionais.</summary>
    Task<PagedResult<UsuarioListItem>> ListAsync(UsuarioListFilter filter, CancellationToken ct = default);

    /// <summary>GET /admin/users/{userId} — dados cadastrais, incluindo o CPF.</summary>
    Task<UsuarioListItem> GetAsync(string userId, CancellationToken ct = default);

    /// <summary>PATCH /admin/users/{userId}/activate — ativa ou desativa a conta.</summary>
    Task ActivateAsync(string userId, bool isAtivo, string? motivo = null, CancellationToken ct = default);
}
