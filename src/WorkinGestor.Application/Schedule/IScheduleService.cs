namespace WorkinGestor.Application.Schedule;

public interface IScheduleService
{
    /// <summary>GET /schedule/availability/{prestador_id} — slots semanais do prestador logado.</summary>
    Task<IReadOnlyList<AvailabilitySlot>> GetMyAvailabilityAsync(CancellationToken ct = default);

    /// <summary>
    /// PUT /schedule/availability — substitui TODOS os slots semanais (a API deleta e recria).
    /// Hora deve estar no formato "HH:mm".
    /// </summary>
    Task<IReadOnlyList<AvailabilitySlot>> ReplaceAvailabilityAsync(IEnumerable<AvailabilitySlot> slots, CancellationToken ct = default);

    /// <summary>GET /schedule/blocks — bloqueios do prestador logado.</summary>
    Task<IReadOnlyList<ScheduleBlock>> ListBlocksAsync(CancellationToken ct = default);

    /// <summary>POST /schedule/blocks — adiciona novo bloqueio.</summary>
    Task<ScheduleBlock> AddBlockAsync(DateTime inicio, DateTime fim, string? motivo, CancellationToken ct = default);

    /// <summary>DELETE /schedule/blocks/{id} — remove bloqueio.</summary>
    Task DeleteBlockAsync(string blockId, CancellationToken ct = default);
}
