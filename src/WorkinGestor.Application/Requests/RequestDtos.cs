using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Requests;

public sealed class RequestListItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("cliente_id")] public string? ClienteId { get; set; }
    [JsonPropertyName("categoria_id")] public string? CategoriaId { get; set; }
    [JsonPropertyName("titulo")] public string? Titulo { get; set; }
    [JsonPropertyName("urgencia")] public string? Urgencia { get; set; }
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("propostas_recebidas")] public int PropostasRecebidas { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}

public sealed class RequestListFilter
{
    public string? Status { get; set; }
    public int Limit { get; set; } = 20;
    public string? Cursor { get; set; }
}

/// <summary>Status válidos de solicitações (CHECK constraint da tabela solicitacoes).</summary>
public static class RequestStatuses
{
    public const string Aberta = "ABERTA";
    public const string EmNegociacao = "EM_NEGOCIACAO";
    public const string Fechada = "FECHADA";
    public const string Cancelada = "CANCELADA";
}
