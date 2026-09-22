using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Metrics;

/// <summary>
/// Métricas do painel admin (GET /api/v1/admin/metrics).
/// </summary>
public sealed class DashboardMetrics
{
    [JsonPropertyName("usuarios_ativos")]
    public int UsuariosAtivos { get; set; }

    [JsonPropertyName("os_ultimo_mes")]
    public int OrdensUltimoMes { get; set; }

    [JsonPropertyName("volume_financeiro_mes")]
    public decimal VolumeFinanceiroMes { get; set; }

    [JsonPropertyName("taxa_conclusao")]
    public decimal TaxaConclusao { get; set; }

    [JsonPropertyName("disputas_abertas")]
    public int DisputasAbertas { get; set; }

    [JsonPropertyName("kyc_pendentes")]
    public int KycPendentes { get; set; }

    [JsonPropertyName("os_por_semana")]
    public List<WeeklyCount> OsPorSemana { get; set; } = new();
}

public sealed class WeeklyCount
{
    [JsonPropertyName("semana")]
    public DateTime Semana { get; set; }

    [JsonPropertyName("quantidade")]
    public int Quantidade { get; set; }
}
