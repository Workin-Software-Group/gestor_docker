using WorkinGestor.Application.Portfolio;
using WorkinGestor.Application.Providers;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Portfolio;

internal sealed class PortfolioService : IPortfolioService
{
    private readonly WorkinApiClient _api;
    private readonly IProviderProfileService _profile;

    public PortfolioService(WorkinApiClient api, IProviderProfileService profile)
    {
        _api = api;
        _profile = profile;
    }

    public async Task<IReadOnlyList<PortfolioMedia>> ListMineAsync(CancellationToken ct = default)
    {
        var me = await _profile.GetMyProfileAsync(ct);
        var list = await _api.GetAsync<List<PortfolioMedia>>(
            $"portfolio/{Uri.EscapeDataString(me.Id)}", ct);
        return list;
    }

    public Task<PortfolioMedia> AddAsync(string tipo, string url, string? descricao, CancellationToken ct = default)
        => _api.PostAsync<PortfolioMedia>("portfolio", new { tipo, url, descricao }, ct);

    public Task DeleteAsync(string midiaId, CancellationToken ct = default)
        => _api.DeleteAsync($"portfolio/{Uri.EscapeDataString(midiaId)}", ct);
}
