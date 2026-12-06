using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Certificates;

/// <summary>
/// Certificado que o prestador enviou para uma categoria do perfil (GET /admin/certificados).
/// Aprovado, vira o selo "certificado" nos serviços e no perfil daquela categoria.
/// </summary>
public sealed class CertificateItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("prestador_id")] public string? PrestadorId { get; set; }
    [JsonPropertyName("usuario_id")] public string? UsuarioId { get; set; }
    [JsonPropertyName("categoria_id")] public string? CategoriaId { get; set; }
    /// <summary>Nome da categoria (null se a categoria não tiver nome).</summary>
    [JsonPropertyName("categoria")] public string? Categoria { get; set; }
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("motivo_recusa")] public string? MotivoRecusa { get; set; }
    [JsonPropertyName("revisado_em")] public DateTime? RevisadoEm { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }

    /// <summary>
    /// Só no detalhe (GET /admin/certificados/{id}): link assinado do arquivo (imagem ou PDF),
    /// válido por 5 minutos. Null se o arquivo não existir mais.
    /// </summary>
    [JsonPropertyName("arquivo_url")] public string? ArquivoUrl { get; set; }
}

public sealed class CertificateFilter
{
    public int Limit { get; set; } = 10;
    public string? Cursor { get; set; }
    public string? Status { get; set; } = CertificateStatuses.Pendente;
    public string? PrestadorId { get; set; }
    /// <summary>Só para a tela mostrar o nome no filtro por prestador; não vai para a API.</summary>
    public string? PrestadorUsuarioId { get; set; }
}

public static class CertificateStatuses
{
    public const string Pendente = "PENDENTE";
    public const string Aprovado = "APROVADO";
    public const string Recusado = "RECUSADO";
    /// <summary>Era o aprovado da categoria, mas um certificado mais novo foi aprovado no lugar.</summary>
    public const string Substituido = "SUBSTITUIDO";
}
