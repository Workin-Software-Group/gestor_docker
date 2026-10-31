namespace WorkinGestor.Application.Users;

/// <summary>
/// Descobre o nome de uma pessoa a partir do ID. Várias listagens da API devolvem só IDs
/// (KYC, saques, OS, solicitações, disputas, auditoria); as telas usam isto para mostrar o nome.
/// Os resultados ficam em cache durante a sessão.
/// </summary>
public interface IPersonNameResolver
{
    /// <summary>Nome do usuário (GET admin/users/{id}); null se não encontrar ou a API falhar.</summary>
    Task<string?> GetUserNameAsync(string usuarioId);

    /// <summary>Nome do prestador pelo ID de prestador (GET providers/{id}); null se não encontrar ou a API falhar.</summary>
    Task<string?> GetProviderNameAsync(string prestadorId);
}
