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
    public string? CodigoOs { get; set; }
    public int Limit { get; set; } = 10;
    public string? Cursor { get; set; }
}

/// <summary>
/// Status válidos de OS (CHECK constraint da tabela ordens_servico), ordenados pelo fluxo natural:
/// AGUARDANDO_PAGAMENTO → AGUARDANDO_AGENDAMENTO → AGENDADO → EM_ANDAMENTO → CONCLUIDO → FINALIZADO
/// (ou CANCELADO/EM_DISPUTA).
/// </summary>
public static class OrderStatuses
{
    public const string AguardandoPagamento = "AGUARDANDO_PAGAMENTO";
    // Status novo da API em produção: pago, mas ainda sem data combinada com o prestador.
    public const string AguardandoAgendamento = "AGUARDANDO_AGENDAMENTO";
    public const string Agendado = "AGENDADO";
    public const string EmAndamento = "EM_ANDAMENTO";
    public const string Concluido = "CONCLUIDO";
    public const string Finalizado = "FINALIZADO";
    public const string Cancelado = "CANCELADO";
    public const string EmDisputa = "EM_DISPUTA";
}
