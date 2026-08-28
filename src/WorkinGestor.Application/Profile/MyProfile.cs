using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Profile;

/// <summary>Perfil completo do usuário (cliente/prestador) — espelha GET /users/me.</summary>
public sealed class MyProfile
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("nome")] public string Nome { get; set; } = string.Empty;
    [JsonPropertyName("email")] public string Email { get; set; } = string.Empty;
    [JsonPropertyName("telefone")] public string? Telefone { get; set; }
    [JsonPropertyName("tipo_usuario")] public string TipoUsuario { get; set; } = string.Empty;
    [JsonPropertyName("is_verificado")] public bool IsVerificado { get; set; }
    [JsonPropertyName("is_ativo")] public bool IsAtivo { get; set; }
    [JsonPropertyName("foto_perfil")] public string? FotoPerfil { get; set; }
    [JsonPropertyName("ultimo_login")] public DateTime? UltimoLogin { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}
