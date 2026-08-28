using WorkinGestor.Application.Auth;

namespace WorkinGestor.Infrastructure.Auth;

public interface ITokenStorage
{
    Task SetAsync(string accessToken, string refreshToken, UsuarioBasico usuario);
    Task<string?> GetAccessTokenAsync();
    Task<string?> GetRefreshTokenAsync();
    Task<UsuarioBasico?> GetUsuarioAsync();
    Task ClearAsync();
}
