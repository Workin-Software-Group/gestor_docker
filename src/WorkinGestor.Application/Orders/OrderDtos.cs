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
/// AGUARDANDO_AGENDAMENTO → AGUARDANDO_PAGAMENTO → AGENDADO → EM_ANDAMENTO → CONCLUIDO → FINALIZADO
/// (ou CANCELADO/EM_DISPUTA). PAGAMENTO_CONFIRMADO só aparece quando o admin força o status.
/// </summary>
public static class OrderStatuses
{
    // Proposta aceita; o prestador ainda não marcou a data.
    public const string AguardandoAgendamento = "AGUARDANDO_AGENDAMENTO";
    // Data marcada; aguardando o Pix do cliente.
    public const string AguardandoPagamento = "AGUARDANDO_PAGAMENTO";
    public const string PagamentoConfirmado = "PAGAMENTO_CONFIRMADO";
    public const string Agendado = "AGENDADO";
    public const string EmAndamento = "EM_ANDAMENTO";
    public const string Concluido = "CONCLUIDO";
    public const string Finalizado = "FINALIZADO";
    public const string Cancelado = "CANCELADO";
    public const string EmDisputa = "EM_DISPUTA";
}
