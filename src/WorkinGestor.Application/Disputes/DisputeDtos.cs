using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Disputes;

public sealed class DisputeListItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("ordem_servico_id")] public string OrdemServicoId { get; set; } = string.Empty;
    [JsonPropertyName("aberto_por")] public string? AbertoPor { get; set; }
    [JsonPropertyName("motivo")] public string Motivo { get; set; } = string.Empty;
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}

public sealed class DisputeListFilter
{
    public string? Status { get; set; }
    public int Limit { get; set; } = 10;
    public string? Cursor { get; set; }
}

/// <summary>Tipos válidos: FAVOR_CLIENTE, FAVOR_PRESTADOR, DIVIDIDO</summary>
public static class DisputeResolucao
{
    public const string FavorCliente = "FAVOR_CLIENTE";
    public const string FavorPrestador = "FAVOR_PRESTADOR";
    public const string Dividido = "DIVIDIDO";
}
