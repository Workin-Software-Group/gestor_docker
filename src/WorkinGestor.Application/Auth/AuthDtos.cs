using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Auth;

/// <summary>Body de POST /api/v1/auth/login</summary>
public sealed class LoginRequest
{
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("senha")]
    public string Senha { get; set; } = string.Empty;
}

/// <summary>Body de POST /api/v1/auth/refresh</summary>
public sealed class RefreshRequest
{
    [JsonPropertyName("refresh_token")]
    public string RefreshToken { get; set; } = string.Empty;
}

/// <summary>Body de POST /api/v1/auth/logout</summary>
public sealed class LogoutRequest
{
    [JsonPropertyName("refresh_token")]
    public string RefreshToken { get; set; } = string.Empty;
}

/// <summary>Resposta de login/register — vem dentro de { "data": ... }</summary>
public sealed class LoginResponse
{
    [JsonPropertyName("access_token")]
    public string AccessToken { get; set; } = string.Empty;

    [JsonPropertyName("refresh_token")]
    public string RefreshToken { get; set; } = string.Empty;

    [JsonPropertyName("usuario")]
    public UsuarioBasico Usuario { get; set; } = new();
}

/// <summary>Dados básicos do usuário retornados no login.</summary>
public sealed class UsuarioBasico
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("tipo_usuario")]
    public string TipoUsuario { get; set; } = string.Empty;

    [JsonPropertyName("foto_perfil")]
    public string? FotoPerfil { get; set; }

    /// <summary>
    /// Indica se o usuário é admin da plataforma. Hoje a API não retorna esse campo no login,
    /// então preenchemos via sondagem em GET /admin/metrics após autenticação
    /// (200 = admin, 403 = não-admin). Sugestão: a API expor "is_admin" no login e /users/me.
    /// </summary>
    [JsonPropertyName("is_admin")]
    public bool IsAdmin { get; set; }
}
