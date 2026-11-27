using System.Text.Json;
using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Payments;

/// <summary>
/// Cobrança Pix de uma OS no Mercado Pago (GET /admin/payments). Cada OS pode ter várias
/// tentativas: um Pix expirado gera uma cobrança nova com <see cref="Tentativa"/> maior.
/// </summary>
public sealed class PaymentItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("order_id")] public string? OrderId { get; set; }
    [JsonPropertyName("mp_payment_id")] public string? MpPaymentId { get; set; }
    [JsonPropertyName("mp_order_id")] public string? MpOrderId { get; set; }
    [JsonPropertyName("tentativa")] public int? Tentativa { get; set; }
    [JsonPropertyName("metodo")] public string? Metodo { get; set; }
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("mp_status")] public string? MpStatus { get; set; }
    [JsonPropertyName("mp_status_detail")] public string? MpStatusDetail { get; set; }

    /// <summary>Valor do serviço (o que o prestador combinou).</summary>
    [JsonPropertyName("valor_servico")] public decimal? ValorServico { get; set; }
    /// <summary>Taxa cobrada do cliente por cima do serviço.</summary>
    [JsonPropertyName("taxa_cliente")] public decimal? TaxaCliente { get; set; }
    /// <summary>Total cobrado no Pix (serviço + taxa).</summary>
    [JsonPropertyName("amount")] public decimal? Amount { get; set; }
    [JsonPropertyName("tarifa_gateway")] public decimal? TarifaGateway { get; set; }
    [JsonPropertyName("valor_reembolsado")] public decimal? ValorReembolsado { get; set; }
    [JsonPropertyName("capturado")] public bool? Capturado { get; set; }

    [JsonPropertyName("expira_em")] public DateTime? ExpiraEm { get; set; }
    [JsonPropertyName("aprovado_em")] public DateTime? AprovadoEm { get; set; }
    [JsonPropertyName("created_at")] public DateTime? CriadoEm { get; set; }
    [JsonPropertyName("updated_at")] public DateTime? AtualizadoEm { get; set; }

    /// <summary>Último aviso do Mercado Pago, cru. Só vem no detalhe (GET /admin/payments/{id}).</summary>
    [JsonPropertyName("raw_webhook_payload")] public JsonElement? RawWebhookPayload { get; set; }
}

/// <summary>Resposta de POST /admin/payments/{id}/sync: a cobrança atualizada e o que mudou.</summary>
public sealed class PaymentSyncResult
{
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("mp_status")] public string? MpStatus { get; set; }
    [JsonPropertyName("status_anterior")] public string? StatusAnterior { get; set; }
    [JsonPropertyName("status_alterado")] public bool StatusAlterado { get; set; }
    /// <summary>True se a reconsulta destravou a OS (saiu de AGUARDANDO_PAGAMENTO).</summary>
    [JsonPropertyName("pagamento_confirmado_na_os")] public bool PagamentoConfirmadoNaOs { get; set; }
}

public sealed class PaymentListFilter
{
    public int Limit { get; set; } = 10;
    public string? Cursor { get; set; }
    public string? Status { get; set; }
    public string? OrderId { get; set; }
}

/// <summary>Status da cobrança (enum PaymentStatus da API, em minúsculas como o Mercado Pago).</summary>
public static class PaymentStatuses
{
    public const string Pending = "pending";
    public const string Approved = "approved";
    public const string Rejected = "rejected";
    public const string Cancelled = "cancelled";
    public const string Refunded = "refunded";
    public const string ChargedBack = "charged_back";
}
