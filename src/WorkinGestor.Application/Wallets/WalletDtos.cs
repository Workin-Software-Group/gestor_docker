using System.Text.Json.Serialization;
using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Wallets;

/// <summary>Resposta de GET /admin/wallets/{usuario_id}: saldos + página do extrato (paginada pelo meta).</summary>
public sealed class WalletDetail
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("usuario_id")] public string UsuarioId { get; set; } = string.Empty;
    [JsonPropertyName("saldo")] public decimal Saldo { get; set; }
    [JsonPropertyName("saldo_bloqueado")] public decimal SaldoBloqueado { get; set; }
    [JsonPropertyName("movimentos")] public List<WalletMovement> Movimentos { get; set; } = new();

    [JsonIgnore] public decimal Total => Saldo + SaldoBloqueado;

    /// <summary>Preenchido pelo serviço a partir do meta da resposta.</summary>
    [JsonIgnore] public bool HasMore { get; set; }
    [JsonIgnore] public string? NextCursor { get; set; }
}

public sealed class WalletMovement
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("tipo")] public string? Tipo { get; set; }
    [JsonPropertyName("valor")] public decimal? Valor { get; set; }
    [JsonPropertyName("saldo_apos")] public decimal? SaldoApos { get; set; }
    [JsonPropertyName("descricao")] public string? Descricao { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}
