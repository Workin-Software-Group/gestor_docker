using WorkinGestor.Application.Profile;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Profile;

internal sealed class ProfileService : IProfileService
{
    private readonly WorkinApiClient _api;
    public ProfileService(WorkinApiClient api) => _api = api;

    public Task<MyProfile> GetMeAsync(CancellationToken ct = default)
        => _api.GetAsync<MyProfile>("users/me", ct);

    public Task<MyProfile> UpdateMeAsync(string? nome, string? telefone, string? fotoPerfil, CancellationToken ct = default)
    {
        var body = new Dictionary<string, object?>();
        if (nome is not null) body["nome"] = nome;
        if (telefone is not null) body["telefone"] = telefone;
        if (fotoPerfil is not null) body["foto_perfil"] = fotoPerfil;
        return _api.PutAsync<MyProfile>("users/me", body, ct);
    }

    public async Task ChangePasswordAsync(string senhaAtual, string novaSenha, CancellationToken ct = default)
    {
        await _api.PatchAsync<object>("users/me/password", new
        {
            senha_atual = senhaAtual,
            nova_senha = novaSenha,
        }, ct);
    }
}
