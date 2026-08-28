using System.Text.Json.Serialization;
using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Orders;

/// <summary>
/// Ordem de serviço com campos extras (data_agendada/inicio/fim) retornados por GET /orders.
/// O OrderListItem (em Application/Orders/OrderDtos.cs) é usado pelo admin que retorna menos campos.
/// </summary>
public sealed class ProviderOrderItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("codigo_os")] public string? CodigoOs { get; set; }
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("valor_final")] public decimal? ValorFinal { get; set; }
    [JsonPropertyName("data_agendada")] public DateTime? DataAgendada { get; set; }
    [JsonPropertyName("data_inicio")] public DateTime? DataInicio { get; set; }
    [JsonPropertyName("data_fim")] public DateTime? DataFim { get; set; }
    [JsonPropertyName("cliente_id")] public string? ClienteId { get; set; }
    [JsonPropertyName("prestador_id")] public string? PrestadorId { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}

public interface IProviderOrdersService
{
    /// <summary>GET /orders — orders do prestador logado (API filtra pelo token).</summary>
    Task<PagedResult<ProviderOrderItem>> ListMineAsync(string? status, int limit = 20, string? cursor = null, CancellationToken ct = default);

    /// <summary>
    /// PATCH /orders/{id}/schedule — agenda a OS (só válido em AGUARDANDO_PAGAMENTO → AGENDADO).
    /// Precisa vir antes de <see cref="StartAsync"/>.
    /// </summary>
    Task ScheduleAsync(string orderId, DateTime dataAgendada, CancellationToken ct = default);

    /// <summary>PATCH /orders/{id}/start — marca como em andamento (só válido em AGENDADO → EM_ANDAMENTO).</summary>
    Task StartAsync(string orderId, CancellationToken ct = default);

    /// <summary>PATCH /orders/{id}/complete — marca como concluída, aguardando aprovação do cliente (EM_ANDAMENTO → CONCLUIDO).</summary>
    Task CompleteAsync(string orderId, CancellationToken ct = default);
}
