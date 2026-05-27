using WorkinGestor.Application.Auth;

namespace WorkinGestor.Infrastructure.Auth;

/// <summary>
/// Armazenamento de tokens JWT e dados do usuário logado.
/// Implementação atual usa ProtectedSessionStorage (criptografado no servidor,
/// persistido na sessão do browser; some quando a aba fecha).
/// </summary>
public interface ITokenStorage
{
    Task<string?> GetAccessTokenAsync();
    Task<string?> GetRefreshTokenAsync();
    Task<UsuarioBasico?> GetUsuarioAsync();
    Task SetAsync(string accessToken, string refreshToken, UsuarioBasico usuario);
    Task ClearAsync();
}
