using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Transactions;

public sealed class TransactionListItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("tipo")] public string Tipo { get; set; } = string.Empty;
    [JsonPropertyName("gateway")] public string? Gateway { get; set; }
    [JsonPropertyName("valor_total")] public decimal? ValorTotal { get; set; }
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}

public sealed class TransactionListFilter
{
    public string? Tipo { get; set; }
    public string? Status { get; set; }
    public int Limit { get; set; } = 20;
    public string? Cursor { get; set; }
}
