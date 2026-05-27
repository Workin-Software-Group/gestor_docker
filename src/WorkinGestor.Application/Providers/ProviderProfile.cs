using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Providers;

/// <summary>Perfil de prestador retornado por GET /providers/me.</summary>
public sealed class ProviderProfile
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("usuario_id")] public string UsuarioId { get; set; } = string.Empty;
    [JsonPropertyName("descricao")] public string? Descricao { get; set; }
    [JsonPropertyName("avaliacao")] public decimal Avaliacao { get; set; }
    [JsonPropertyName("total_avaliacoes")] public int TotalAvaliacoes { get; set; }
    [JsonPropertyName("total_servicos")] public int TotalServicos { get; set; }
    [JsonPropertyName("taxa_cancelamento")] public decimal TaxaCancelamento { get; set; }
    [JsonPropertyName("tempo_resposta_minutos")] public int? TempoRespostaMinutos { get; set; }
    [JsonPropertyName("is_ativo")] public bool IsAtivo { get; set; }
}

public interface IProviderProfileService
{
    /// <summary>
    /// GET /providers/me — retorna o perfil de prestador do usuário logado.
    /// O <see cref="ProviderProfile.Id"/> é o "prestador_id" usado em outros endpoints.
    /// Cacheado pelo provider service no escopo do circuito.
    /// </summary>
    Task<ProviderProfile> GetMyProfileAsync(CancellationToken ct = default);
}
