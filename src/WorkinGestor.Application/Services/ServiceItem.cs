using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Services;

public sealed class ServiceItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("titulo")] public string Titulo { get; set; } = string.Empty;
    [JsonPropertyName("descricao")] public string Descricao { get; set; } = string.Empty;
    [JsonPropertyName("preco_base")] public decimal? PrecoBase { get; set; }
    [JsonPropertyName("is_ativo")] public bool IsAtivo { get; set; }
    [JsonPropertyName("categoria_id")] public string CategoriaId { get; set; } = string.Empty;
    [JsonPropertyName("prestador_id")] public string PrestadorId { get; set; } = string.Empty;
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}
