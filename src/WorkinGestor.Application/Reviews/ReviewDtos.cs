using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Reviews;

/// <summary>Avaliação da listagem admin (GET /api/v1/admin/reviews).</summary>
public sealed class ReviewListItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("nota")] public int Nota { get; set; }
    [JsonPropertyName("comentario")] public string? Comentario { get; set; }
    [JsonPropertyName("tipo_avaliacao")] public string TipoAvaliacao { get; set; } = string.Empty;
    [JsonPropertyName("ordem_servico_id")] public string? OrdemServicoId { get; set; }
    [JsonPropertyName("codigo_os")] public string? CodigoOs { get; set; }
    [JsonPropertyName("avaliador")] public ReviewPerson? Avaliador { get; set; }
    [JsonPropertyName("avaliado")] public ReviewPerson? Avaliado { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}

public sealed class ReviewPerson
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("nome")] public string Nome { get; set; } = string.Empty;
    [JsonPropertyName("foto_perfil")] public string? FotoPerfil { get; set; }
}

/// <summary>Números do conjunto inteiro, não só da página (GET /api/v1/admin/reviews/summary).</summary>
public sealed class ReviewSummary
{
    [JsonPropertyName("total")] public int Total { get; set; }
    [JsonPropertyName("media")] public decimal? Media { get; set; }
    /// <summary>Chaves "1".."5" → quantidade de avaliações com aquela nota.</summary>
    [JsonPropertyName("distribuicao")] public Dictionary<string, int> Distribuicao { get; set; } = new();
    [JsonPropertyName("negativas")] public int Negativas { get; set; }
    [JsonPropertyName("ultimos_30_dias")] public int Ultimos30Dias { get; set; }
}

public sealed class ReviewListFilter
{
    /// <summary><see cref="ReviewTypes"/>; null = os dois sentidos.</summary>
    public string? Tipo { get; set; }
    public int? Nota { get; set; }
    /// <summary>Nota máxima (ex.: 2 = só negativas).</summary>
    public int? NotaMax { get; set; }
    public int Limit { get; set; } = 20;
    public string? Cursor { get; set; }
}

public static class ReviewTypes
{
    public const string ClienteAvaliaPrestador = "CLIENTE_AVALIA_PRESTADOR";
    public const string PrestadorAvaliaCliente = "PRESTADOR_AVALIA_CLIENTE";
}
