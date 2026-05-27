using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Withdrawals;

public sealed class WithdrawalListItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("usuario_id")] public string? UsuarioId { get; set; }
    [JsonPropertyName("valor")] public decimal? Valor { get; set; }
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("conta_bancaria_id")] public string? ContaBancariaId { get; set; }
    [JsonPropertyName("solicitado_em")] public DateTime? SolicitadoEm { get; set; }
}

public sealed class WithdrawalListFilter
{
    public int Limit { get; set; } = 20;
    public string? Cursor { get; set; }
}
