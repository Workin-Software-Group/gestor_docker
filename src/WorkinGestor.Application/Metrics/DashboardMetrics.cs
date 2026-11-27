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

    [JsonPropertyName("saques_pendentes")]
    public int SaquesPendentes { get; set; }

    [JsonPropertyName("denuncias_pendentes")]
    public int DenunciasPendentes { get; set; }

    /// <summary>Reembolsos que o gateway não conseguiu estornar e precisam de ação manual.</summary>
    [JsonPropertyName("reembolsos_pendentes_manual")]
    public int ReembolsosPendentesManual { get; set; }

    /// <summary>Fotos de perfil/capa trocadas e ainda não revisadas. 0 enquanto a API não tiver a moderação de fotos.</summary>
    [JsonPropertyName("fotos_pendentes")]
    public int FotosPendentes { get; set; }

    /// <summary>Não vem mais na API atual; o gráfico do dashboard some quando a lista está vazia.</summary>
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
