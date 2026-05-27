using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Kyc;

/// <summary>Item retornado por GET /admin/kyc/pending.</summary>
public sealed class KycListItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("usuario_id")] public string UsuarioId { get; set; } = string.Empty;
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("documento_url")] public string? DocumentoUrl { get; set; }
    [JsonPropertyName("selfie_url")] public string? SelfieUrl { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}

public sealed class KycListFilter
{
    public int Limit { get; set; } = 20;
    public string? Cursor { get; set; }
}
