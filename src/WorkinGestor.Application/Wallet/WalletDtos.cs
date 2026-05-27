using System.Text.Json.Serialization;
using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Wallet;

public sealed class WalletBalance
{
    [JsonPropertyName("saldo")] public decimal Saldo { get; set; }
    [JsonPropertyName("saldo_bloqueado")] public decimal SaldoBloqueado { get; set; }
}

public sealed class WalletMovement
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("tipo")] public string Tipo { get; set; } = string.Empty;
    [JsonPropertyName("valor")] public decimal? Valor { get; set; }
    [JsonPropertyName("saldo_apos")] public decimal? SaldoApos { get; set; }
    [JsonPropertyName("descricao")] public string? Descricao { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}

public interface IWalletService
{
    /// <summary>GET /wallet — saldo disponível e saldo bloqueado.</summary>
    Task<WalletBalance> GetBalanceAsync(CancellationToken ct = default);

    /// <summary>GET /wallet/statement — extrato paginado de movimentações.</summary>
    Task<PagedResult<WalletMovement>> GetStatementAsync(int limit = 20, string? cursor = null, CancellationToken ct = default);
}
