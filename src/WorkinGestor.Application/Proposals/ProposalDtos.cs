using System.Text.Json.Serialization;
using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Proposals;

public sealed class ProposalListItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("solicitacao_id")] public string? SolicitacaoId { get; set; }
    [JsonPropertyName("prestador_id")] public string? PrestadorId { get; set; }
    [JsonPropertyName("proposta_pai_id")] public string? PropostaPaiId { get; set; }
    [JsonPropertyName("rodada_negociacao")] public int? RodadaNegociacao { get; set; }
    [JsonPropertyName("valor")] public decimal? Valor { get; set; }
    [JsonPropertyName("prazo_dias")] public int? PrazoDias { get; set; }
    [JsonPropertyName("mensagem")] public string? Mensagem { get; set; }
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}

public sealed class ProposalListFilter
{
    public string? Status { get; set; }
    public int Limit { get; set; } = 20;
    public string? Cursor { get; set; }
}

public interface IProposalsService
{
    /// <summary>GET /proposals?status= — retorna propostas do prestador logado (a API filtra pelo token).</summary>
    Task<PagedResult<ProposalListItem>> ListMineAsync(ProposalListFilter filter, CancellationToken ct = default);
}
