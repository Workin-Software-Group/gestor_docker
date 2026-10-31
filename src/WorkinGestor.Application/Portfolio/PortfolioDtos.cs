using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Portfolio;

/// <summary>Prestador da listagem pública (GET /api/v1/providers) — só os campos usados na moderação.</summary>
public sealed class PortfolioProvider
{
    /// <summary>ID do prestador (não do usuário) — é o que a rota de portfólio espera.</summary>
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("usuario_id")] public string? UsuarioId { get; set; }
    [JsonPropertyName("nome")] public string Nome { get; set; } = string.Empty;
    [JsonPropertyName("foto_perfil")] public string? FotoPerfil { get; set; }
    [JsonPropertyName("is_ativo")] public bool IsAtivo { get; set; }
    [JsonPropertyName("is_verificado")] public bool IsVerificado { get; set; }
    [JsonPropertyName("categorias")] public List<string> Categorias { get; set; } = new();
}

/// <summary>Mídia do portfólio (GET /api/v1/portfolio/{prestador_id}).</summary>
public sealed class PortfolioMedia
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    /// <summary><see cref="PortfolioMediaTypes"/>.</summary>
    [JsonPropertyName("tipo")] public string Tipo { get; set; } = string.Empty;
    [JsonPropertyName("url")] public string Url { get; set; } = string.Empty;
    [JsonPropertyName("descricao")] public string? Descricao { get; set; }
    /// <summary>A API marcou o arquivo como perdido no Storage; o prestador precisa enviar de novo.</summary>
    [JsonPropertyName("reenvio_necessario")] public bool ReenvioNecessario { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}

public sealed class PortfolioProviderFilter
{
    /// <summary>Busca por nome (q da API).</summary>
    public string? Search { get; set; }
    public int Limit { get; set; } = 10;
    public string? Cursor { get; set; }
}

public static class PortfolioMediaTypes
{
    public const string Foto = "FOTO";
    public const string Video = "VIDEO";
}
