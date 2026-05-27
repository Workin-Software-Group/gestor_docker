using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Schedule;

public sealed class AvailabilitySlot
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    /// <summary>0=Domingo, 1=Segunda, ..., 6=Sábado</summary>
    [JsonPropertyName("dia_semana")] public int DiaSemana { get; set; }
    [JsonPropertyName("hora_inicio")] public string HoraInicio { get; set; } = "08:00";
    [JsonPropertyName("hora_fim")] public string HoraFim { get; set; } = "18:00";
}

public sealed class ScheduleBlock
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("inicio")] public DateTime Inicio { get; set; }
    [JsonPropertyName("fim")] public DateTime Fim { get; set; }
    [JsonPropertyName("motivo")] public string? Motivo { get; set; }
}
