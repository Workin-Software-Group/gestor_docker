using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Orders;

public sealed class OrderListItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("codigo_os")] public string? CodigoOs { get; set; }
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("valor_final")] public decimal? ValorFinal { get; set; }
    [JsonPropertyName("cliente_id")] public string? ClienteId { get; set; }
    [JsonPropertyName("prestador_id")] public string? PrestadorId { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}

public sealed class OrderListFilter
{
    public string? Status { get; set; }
    public int Limit { get; set; } = 20;
    public string? Cursor { get; set; }
}

/// <summary>Status válidos de OS, ordenados pelo fluxo natural.</summary>
public static class OrderStatuses
{
    public const string AguardandoPagamento = "AGUARDANDO_PAGAMENTO";
    public const string EmExecucao = "EM_EXECUCAO";
    public const string Finalizado = "FINALIZADO";
    public const string Cancelado = "CANCELADO";
}
