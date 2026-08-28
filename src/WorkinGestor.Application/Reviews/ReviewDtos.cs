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

/// <summary>
/// GET /reviews/provider/{prestador_id} devolve "data" como um OBJETO { reviews, summary },
/// não uma lista simples — por isso não dá pra usar GetPagedAsync/PagedResult aqui.
/// </summary>
public sealed class ReviewsSummary
{
    [JsonPropertyName("total")] public int Total { get; set; }
    [JsonPropertyName("distribuicao_notas")] public Dictionary<string, int> DistribuicaoNotas { get; set; } = new();
}

public sealed class ReviewsListResponse
{
    [JsonPropertyName("reviews")] public List<ReviewItem> Reviews { get; set; } = new();
    [JsonPropertyName("summary")] public ReviewsSummary Summary { get; set; } = new();
}

/// <summary>Página de avaliações + resumo agregado (nota total/distribuição vêm da API, não do client).</summary>
public sealed class ReviewsPage
{
    public IReadOnlyList<ReviewItem> Items { get; init; } = Array.Empty<ReviewItem>();
    public bool HasMore { get; init; }
    public string? NextCursor { get; init; }
    public int Total { get; init; }
    public IReadOnlyDictionary<string, int> DistribuicaoNotas { get; init; } = new Dictionary<string, int>();
}

public interface IReviewsService
{
    /// <summary>GET /reviews/provider/{prestador_id} — avaliações recebidas (CLIENTE → PRESTADOR) + resumo agregado.</summary>
    Task<ReviewsPage> ListMineAsync(int limit = 20, string? cursor = null, CancellationToken ct = default);
}
