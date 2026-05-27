using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Portfolio;

public sealed class PortfolioMedia
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("tipo")] public string Tipo { get; set; } = "FOTO"; // "FOTO" ou "VIDEO"
    [JsonPropertyName("url")] public string Url { get; set; } = string.Empty;
    [JsonPropertyName("descricao")] public string? Descricao { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}

public interface IPortfolioService
{
    /// <summary>GET /portfolio/{prestador_id} — mídias do prestador logado.</summary>
    Task<IReadOnlyList<PortfolioMedia>> ListMineAsync(CancellationToken ct = default);

    /// <summary>POST /portfolio — adiciona nova mídia (tipo: "FOTO" ou "VIDEO").</summary>
    Task<PortfolioMedia> AddAsync(string tipo, string url, string? descricao, CancellationToken ct = default);

    /// <summary>DELETE /portfolio/{midia_id} — remove mídia (hard delete).</summary>
    Task DeleteAsync(string midiaId, CancellationToken ct = default);
}
