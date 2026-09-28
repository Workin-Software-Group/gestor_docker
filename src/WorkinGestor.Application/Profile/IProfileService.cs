namespace WorkinGestor.Application.Profile;

public interface IProfileService
{
    Task<MyProfile> GetMeAsync(CancellationToken ct = default);
    Task<MyProfile> UpdateMeAsync(string? nome, string? telefone, string? fotoPerfil, CancellationToken ct = default);
    Task ChangePasswordAsync(string senhaAtual, string novaSenha, CancellationToken ct = default);
}
