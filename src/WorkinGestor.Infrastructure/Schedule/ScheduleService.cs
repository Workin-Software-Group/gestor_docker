using WorkinGestor.Application.Providers;
using WorkinGestor.Application.Schedule;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Schedule;

internal sealed class ScheduleService : IScheduleService
{
    private readonly WorkinApiClient _api;
    private readonly IProviderProfileService _profile;

    public ScheduleService(WorkinApiClient api, IProviderProfileService profile)
    {
        _api = api;
        _profile = profile;
    }

    public async Task<IReadOnlyList<AvailabilitySlot>> GetMyAvailabilityAsync(CancellationToken ct = default)
    {
        var me = await _profile.GetMyProfileAsync(ct);
        var list = await _api.GetAsync<List<AvailabilitySlot>>(
            $"schedule/availability/{Uri.EscapeDataString(me.Id)}", ct);
        return list;
    }

    public async Task<IReadOnlyList<AvailabilitySlot>> ReplaceAvailabilityAsync(IEnumerable<AvailabilitySlot> slots, CancellationToken ct = default)
    {
        var body = new
        {
            slots = slots.Select(s => new
            {
                dia_semana = s.DiaSemana,
                hora_inicio = s.HoraInicio,
                hora_fim = s.HoraFim,
            }).ToArray(),
        };
        var list = await _api.PutAsync<List<AvailabilitySlot>>("schedule/availability", body, ct);
        return list;
    }

    public async Task<IReadOnlyList<ScheduleBlock>> ListBlocksAsync(CancellationToken ct = default)
    {
        var list = await _api.GetAsync<List<ScheduleBlock>>("schedule/blocks", ct);
        return list;
    }

    public Task<ScheduleBlock> AddBlockAsync(DateTime inicio, DateTime fim, string? motivo, CancellationToken ct = default)
        => _api.PostAsync<ScheduleBlock>("schedule/blocks", new
        {
            inicio = inicio.ToString("yyyy-MM-ddTHH:mm:ss"),
            fim = fim.ToString("yyyy-MM-ddTHH:mm:ss"),
            motivo,
        }, ct);

    public Task DeleteBlockAsync(string blockId, CancellationToken ct = default)
        => _api.DeleteAsync($"schedule/blocks/{Uri.EscapeDataString(blockId)}", ct);
}
