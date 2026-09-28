using System.Text.Json.Serialization;
using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Notifications;

/// <summary>Item retornado por GET /notifications — disponível pra qualquer usuário logado (admin ou prestador).</summary>
public sealed class NotificationItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("titulo")] public string Titulo { get; set; } = string.Empty;
    [JsonPropertyName("corpo")] public string? Corpo { get; set; }
    [JsonPropertyName("tipo")] public string Tipo { get; set; } = string.Empty;
    [JsonPropertyName("lida")] public bool Lida { get; set; }
    [JsonPropertyName("entidade_id")] public string? EntidadeId { get; set; }
    [JsonPropertyName("criado_em")] public DateTime? CriadoEm { get; set; }
}

public interface INotificationService
{
    /// <summary>GET /notifications — lista notificações do usuário logado. lida=null retorna todas.</summary>
    Task<PagedResult<NotificationItem>> ListAsync(bool? lida = null, int limit = 20, string? cursor = null, CancellationToken ct = default);

    /// <summary>PATCH /notifications/{id}/read — marca uma notificação como lida.</summary>
    Task MarkReadAsync(string notificationId, CancellationToken ct = default);

    /// <summary>PATCH /notifications/read-all — marca todas como lidas.</summary>
    Task MarkAllReadAsync(CancellationToken ct = default);

    /// <summary>DELETE /notifications/{id} — remove uma notificação.</summary>
    Task DeleteAsync(string notificationId, CancellationToken ct = default);
}
