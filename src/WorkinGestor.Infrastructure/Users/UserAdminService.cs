using System.Globalization;
using WorkinGestor.Application.Common;
using WorkinGestor.Application.Users;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Users;

internal sealed class UserAdminService : IUserAdminService
{
    private readonly WorkinApiClient _api;

    public UserAdminService(WorkinApiClient api)
    {
        _api = api;
    }

    public Task<PagedResult<UsuarioListItem>> ListAsync(UsuarioListFilter filter, CancellationToken ct = default)
    {
        // Monta querystring respeitando o que a API espera.
        var query = new List<string>
        {
            $"limit={filter.Limit}",
        };

        if (filter.IsAtivo.HasValue)
            query.Add($"is_ativo={filter.IsAtivo.Value.ToString().ToLowerInvariant()}");

        if (!string.IsNullOrEmpty(filter.TipoUsuario))
            query.Add($"tipo_usuario={Uri.EscapeDataString(filter.TipoUsuario)}");

        if (!string.IsNullOrWhiteSpace(filter.Search))
            query.Add($"q={Uri.EscapeDataString(filter.Search.Trim())}");

        if (!string.IsNullOrEmpty(filter.Cursor))
            query.Add($"cursor={Uri.EscapeDataString(filter.Cursor)}");

        var path = "admin/users?" + string.Join("&", query);
        return _api.GetPagedAsync<UsuarioListItem>(path, ct);
    }

    public Task<UsuarioListItem> GetAsync(string userId, CancellationToken ct = default)
        => _api.GetAsync<UsuarioListItem>($"admin/users/{Uri.EscapeDataString(userId)}", ct);

    public Task ActivateAsync(string userId, bool isAtivo, string? motivo = null, CancellationToken ct = default)
    {
        // Desativar também derruba as sessões do usuário na API; o motivo vai para a auditoria.
        return _api.PatchAsync<object>(
            $"admin/users/{Uri.EscapeDataString(userId)}/activate",
            new { is_ativo = isAtivo, motivo },
            ct);
    }
}
