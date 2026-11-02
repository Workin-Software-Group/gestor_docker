using System.Text.Json;
using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Reports;

/// <summary>Denúncia contra um prestador (GET /api/v1/admin/reports).</summary>
public sealed class ReportListItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("prestador_id")] public string? PrestadorId { get; set; }
    [JsonPropertyName("motivo")] public string Motivo { get; set; } = string.Empty;
    [JsonPropertyName("descricao")] public string? Descricao { get; set; }
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("observacao")] public string? Observacao { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }

    /// <summary>
    /// O Swagger não documenta a resposta, então o nome do campo de quem denunciou não é garantido.
    /// Os campos não mapeados caem aqui e <see cref="DenuncianteId"/> procura entre os nomes prováveis.
    /// </summary>
    [JsonExtensionData] public Dictionary<string, JsonElement>? Extra { get; set; }

    [JsonIgnore]
    public string? DenuncianteId => FirstString("denunciante_id", "usuario_id", "autor_id", "reportado_por", "criado_por");

    private string? FirstString(params string[] keys)
    {
        if (Extra is null) return null;
        foreach (var key in keys)
            if (Extra.TryGetValue(key, out var v) && v.ValueKind == JsonValueKind.String)
                return v.GetString();
        return null;
    }
}

public sealed class ReportListFilter
{
    /// <summary><see cref="ReportStatus"/>; null = todas.</summary>
    public string? Status { get; set; }
    /// <summary><see cref="ReportReasons"/>; null = todos.</summary>
    public string? Motivo { get; set; }
    public string? PrestadorId { get; set; }
    public int Limit { get; set; } = 10;
    public string? Cursor { get; set; }
}

public static class ReportStatus
{
    public const string Pendente = "PENDENTE";
    public const string Procedente = "PROCEDENTE";
    public const string Improcedente = "IMPROCEDENTE";
}

/// <summary>Motivos válidos (enum ReportReason da API).</summary>
public static class ReportReasons
{
    public const string PerfilFalso = "PERFIL_FALSO";
    public const string ConteudoInadequado = "CONTEUDO_INADEQUADO";
    public const string Golpe = "GOLPE";
    public const string ComportamentoAbusivo = "COMPORTAMENTO_ABUSIVO";
    public const string Outro = "OUTRO";

    public static string Label(string? motivo) => motivo switch
    {
        PerfilFalso => "Perfil falso",
        ConteudoInadequado => "Conteúdo inadequado",
        Golpe => "Golpe",
        ComportamentoAbusivo => "Comportamento abusivo",
        Outro => "Outro",
        null or "" => "—",
        _ => motivo,
    };
}
