using System.Text.Json.Serialization;

namespace WorkinGestor.Application.AuditLog;

public sealed class AuditLogItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("usuario_id")] public string? UsuarioId { get; set; }
    [JsonPropertyName("autor_nome")] public string? AutorNome { get; set; }
    [JsonPropertyName("autor_email")] public string? AutorEmail { get; set; }
    [JsonPropertyName("entidade")] public string? Entidade { get; set; }
    [JsonPropertyName("entidade_id")] public string? EntidadeId { get; set; }
    [JsonPropertyName("acao")] public string Acao { get; set; } = string.Empty;
    [JsonPropertyName("dados")] public Dictionary<string, object?>? Dados { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}

public sealed class AuditLogFilter
{
    public int Limit { get; set; } = 10;
    public string? Cursor { get; set; }
    public string? Entidade { get; set; }
    public string? Acao { get; set; }
}
