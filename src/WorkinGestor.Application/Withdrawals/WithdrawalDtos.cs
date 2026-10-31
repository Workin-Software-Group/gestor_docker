using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Withdrawals;

public sealed class WithdrawalListItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("usuario_id")] public string? UsuarioId { get; set; }
    [JsonPropertyName("valor")] public decimal? Valor { get; set; }
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("conta_bancaria_id")] public string? ContaBancariaId { get; set; }
    [JsonPropertyName("codigo_transferencia")] public string? CodigoTransferencia { get; set; }
    [JsonPropertyName("motivo_falha")] public string? MotivoFalha { get; set; }
    [JsonPropertyName("solicitado_em")] public DateTime? SolicitadoEm { get; set; }
    [JsonPropertyName("processado_em")] public DateTime? ProcessadoEm { get; set; }
}

public sealed class WithdrawalListFilter
{
    public int Limit { get; set; } = 10;
    public string? Cursor { get; set; }
    public string? Status { get; set; }
}

public static class WithdrawalStatuses
{
    public const string Solicitado = "SOLICITADO";
    public const string EmProcessamento = "EM_PROCESSAMENTO";
    public const string Concluido = "CONCLUIDO";
    public const string Falhou = "FALHOU";
    public const string Cancelado = "CANCELADO";
}
