using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Moderation;

/// <summary>
/// Troca de foto publicada por um usuário (GET /admin/photo-reviews). A foto já está no ar; a
/// revisão é posterior — recusar remove a foto do perfil e avisa o usuário.
/// </summary>
public sealed class PhotoReviewItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("usuario_id")] public string? UsuarioId { get; set; }
    [JsonPropertyName("prestador_id")] public string? PrestadorId { get; set; }
    [JsonPropertyName("tipo")] public string Tipo { get; set; } = string.Empty;
    /// <summary>URL pública da imagem (só http/https — ver SafeUrl no serviço).</summary>
    [JsonPropertyName("url")] public string? Url { get; set; }
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("motivo")] public string? Motivo { get; set; }
    [JsonPropertyName("revisado_por")] public string? RevisadoPor { get; set; }
    [JsonPropertyName("revisado_em")] public DateTime? RevisadoEm { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
    /// <summary>Só na resposta da recusa: false se a foto já tinha saído do perfil antes.</summary>
    [JsonPropertyName("foto_removida")] public bool? FotoRemovida { get; set; }
}

public sealed class PhotoReviewFilter
{
    public int Limit { get; set; } = 20;
    public string? Cursor { get; set; }
    public string? Status { get; set; } = PhotoReviewStatuses.Pendente;
    public string? Tipo { get; set; }
}

public static class PhotoReviewStatuses
{
    public const string Pendente = "PENDENTE";
    public const string Aprovada = "APROVADA";
    public const string Recusada = "RECUSADA";
    /// <summary>O usuário trocou de novo antes da revisão: essa foto já não está no ar.</summary>
    public const string Substituida = "SUBSTITUIDA";
}

public static class PhotoReviewTypes
{
    public const string Perfil = "PERFIL";
    public const string Capa = "CAPA";
}
