using WorkinGestor.Application.Providers;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Providers;

/// <summary>
/// Cache do perfil de prestador no escopo do circuito Blazor. Várias telas precisam do
/// "prestador_id" — buscar em todas seria ineficiente. Como o escopo é Scoped (= 1 por sessão),
/// uma única chamada à API serve toda a navegação.
/// </summary>
internal sealed class ProviderProfileService : IProviderProfileService
{
    private readonly WorkinApiClient _api;
    private ProviderProfile? _cached;

    public ProviderProfileService(WorkinApiClient api) => _api = api;

    public async Task<ProviderProfile> GetMyProfileAsync(CancellationToken ct = default)
    {
        if (_cached is not null) return _cached;
        _cached = await _api.GetAsync<ProviderProfile>("providers/me", ct);
        return _cached;
    }
}
