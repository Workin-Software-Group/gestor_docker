using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Kyc;

/// <summary>Item retornado por GET /admin/kyc (sem as URLs dos arquivos; elas vêm só no detalhe).</summary>
public sealed class KycListItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("usuario_id")] public string UsuarioId { get; set; } = string.Empty;
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("documento_url")] public string? DocumentoUrl { get; set; }
    [JsonPropertyName("selfie_url")] public string? SelfieUrl { get; set; }
    [JsonPropertyName("reenvio_necessario")] public bool ReenvioNecessario { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}

public sealed class KycListFilter
{
    public int Limit { get; set; } = 20;
    public string? Cursor { get; set; }
}

/// <summary>
/// Retornado por GET /kyc/{id}. documento_url e selfie_url são signed URLs temporárias —
/// exibidas direto no &lt;img&gt;, sem passar pelo token do admin. Como expiram, a tela de
/// detalhe busca de novo a cada abertura em vez de guardar as URLs.
/// </summary>
public sealed class KycDetail
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("usuario_id")] public string UsuarioId { get; set; } = string.Empty;
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("documento_url")] public string? DocumentoUrl { get; set; }
    [JsonPropertyName("selfie_url")] public string? SelfieUrl { get; set; }
    [JsonPropertyName("motivo_recusa")] public string? Motivo { get; set; }
    [JsonPropertyName("reenvio_necessario")] public bool ReenvioNecessario { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}
