using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Users;

/// <summary>
/// Item de listagem de usuário retornado por GET /admin/users.
/// Cada propriedade espelha um campo do response da API (snake_case → camelCase via JsonPropertyName).
/// </summary>
public sealed class UsuarioListItem
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    /// <summary>Só dígitos (11). Usado no KYC para conferir com o documento enviado.</summary>
    [JsonPropertyName("cpf")]
    public string? Cpf { get; set; }

    [JsonPropertyName("tipo_usuario")]
    public string TipoUsuario { get; set; } = string.Empty;

    [JsonPropertyName("is_ativo")]
    public bool IsAtivo { get; set; }

    [JsonPropertyName("is_verificado")]
    public bool IsVerificado { get; set; }

    [JsonPropertyName("is_admin")]
    public bool IsAdmin { get; set; }

    [JsonPropertyName("criado_em")]
    public DateTime? CriadoEm { get; set; }
}
