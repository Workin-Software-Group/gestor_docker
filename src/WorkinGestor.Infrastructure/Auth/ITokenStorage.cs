using WorkinGestor.Application.Auth;

namespace WorkinGestor.Infrastructure.Auth;

public interface ITokenStorage
{
    Task SetAsync(string accessToken, string refreshToken, UsuarioBasico usuario);
    Task<string?> GetAccessTokenAsync();
    Task<string?> GetRefreshTokenAsync();
    Task<UsuarioBasico?> GetUsuarioAsync();

    /// <summary>Token da API do KYC (KycBaseUrl), quando ela é outra API — emitido por ela mesma.</summary>
    Task SetKycAccessTokenAsync(string accessToken);
    Task<string?> GetKycAccessTokenAsync();

    Task ClearAsync();
}
