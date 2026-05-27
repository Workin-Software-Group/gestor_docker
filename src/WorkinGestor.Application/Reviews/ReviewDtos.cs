using System.Text.Json.Serialization;
using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Reviews;

public sealed class ReviewItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("nota")] public int Nota { get; set; }
    [JsonPropertyName("comentario")] public string? Comentario { get; set; }
    [JsonPropertyName("tipo_avaliacao")] public string? TipoAvaliacao { get; set; }
    [JsonPropertyName("avaliador_id")] public string? AvaliadorId { get; set; }
    [JsonPropertyName("avaliado_id")] public string? AvaliadoId { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}

public interface IReviewsService
{
    /// <summary>GET /reviews/provider/{prestador_id} — avaliações recebidas (CLIENTE → PRESTADOR).</summary>
    Task<PagedResult<ReviewItem>> ListMineAsync(int limit = 20, string? cursor = null, CancellationToken ct = default);
}
