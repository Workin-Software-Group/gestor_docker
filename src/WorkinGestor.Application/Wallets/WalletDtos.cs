using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Wallets;

/// <summary>Carteira da listagem admin (GET /api/v1/admin/wallets).</summary>
public sealed class WalletListItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("saldo")] public decimal Saldo { get; set; }
    [JsonPropertyName("saldo_bloqueado")] public decimal SaldoBloqueado { get; set; }
    [JsonPropertyName("total")] public decimal Total { get; set; }
    [JsonPropertyName("ultimo_movimento_em")] public DateTime? UltimoMovimentoEm { get; set; }
    [JsonPropertyName("usuario")] public WalletOwner Usuario { get; set; } = new();
}

public sealed class WalletOwner
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("nome")] public string Nome { get; set; } = string.Empty;
    [JsonPropertyName("email")] public string Email { get; set; } = string.Empty;
    [JsonPropertyName("tipo_usuario")] public string TipoUsuario { get; set; } = string.Empty;
    [JsonPropertyName("is_ativo")] public bool IsAtivo { get; set; }
}

/// <summary>Totais da plataforma (GET /api/v1/admin/wallets/summary).</summary>
public sealed class WalletSummary
{
    [JsonPropertyName("carteiras")] public int Carteiras { get; set; }
    [JsonPropertyName("com_saldo")] public int ComSaldo { get; set; }
    [JsonPropertyName("total_disponivel")] public decimal TotalDisponivel { get; set; }
    [JsonPropertyName("total_bloqueado")] public decimal TotalBloqueado { get; set; }
    [JsonPropertyName("saques_pendentes")] public int SaquesPendentes { get; set; }
    [JsonPropertyName("saques_pendentes_valor")] public decimal SaquesPendentesValor { get; set; }
    [JsonPropertyName("carteiras_sem_dono")] public int CarteirasSemDono { get; set; }
    [JsonPropertyName("usuarios_com_mais_de_uma_carteira")] public int UsuariosComMaisDeUmaCarteira { get; set; }
}

/// <summary>Movimento do extrato (GET /api/v1/admin/wallets/{id}/statement).</summary>
public sealed class WalletMovement
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("tipo")] public string? Tipo { get; set; }
    /// <summary>Com sinal: saque é negativo; liberação de escrow e estorno são positivos.</summary>
    [JsonPropertyName("valor")] public decimal? Valor { get; set; }
    [JsonPropertyName("saldo_apos")] public decimal? SaldoApos { get; set; }
    [JsonPropertyName("descricao")] public string? Descricao { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}

public sealed class WalletListFilter
{
    public string? Search { get; set; }
    public string? TipoUsuario { get; set; }
    /// <summary>true = só com saldo; false = só zeradas; null = todas.</summary>
    public bool? ComSaldo { get; set; }
    public int Limit { get; set; } = 20;
    public string? Cursor { get; set; }
}
