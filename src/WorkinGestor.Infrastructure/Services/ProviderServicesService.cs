using WorkinGestor.Application.Common;
using WorkinGestor.Application.Providers;
using WorkinGestor.Application.Services;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Services;

internal sealed class ProviderServicesService : IProviderServicesService
{
    private readonly WorkinApiClient _api;
    private readonly IProviderProfileService _profile;

    public ProviderServicesService(WorkinApiClient api, IProviderProfileService profile)
    {
        _api = api;
        _profile = profile;
    }

    public async Task<PagedResult<ServiceItem>> ListMineAsync(int limit = 50, string? cursor = null, CancellationToken ct = default)
    {
        var me = await _profile.GetMyProfileAsync(ct);
        var query = new List<string>
        {
            $"prestador_id={Uri.EscapeDataString(me.Id)}",
            $"limit={limit}",
        };
        if (!string.IsNullOrEmpty(cursor))
            query.Add($"cursor={Uri.EscapeDataString(cursor)}");

        return await _api.GetPagedAsync<ServiceItem>("services?" + string.Join("&", query), ct);
    }

    public Task<ServiceItem> CreateAsync(string titulo, string descricao, decimal precoBase, string categoriaId, CancellationToken ct = default)
        => _api.PostAsync<ServiceItem>("services", new
        {
            titulo,
            descricao,
            preco_base = precoBase,
            categoria_id = categoriaId,
        }, ct);

    public Task<ServiceItem> UpdateAsync(string serviceId, string? titulo, string? descricao, decimal? precoBase, string? categoriaId, CancellationToken ct = default)
    {
        // Só envia campos não-nulos (a API trata como patch parcial via Optional[None])
        var body = new Dictionary<string, object?>();
        if (titulo is not null) body["titulo"] = titulo;
        if (descricao is not null) body["descricao"] = descricao;
        if (precoBase is not null) body["preco_base"] = precoBase;
        if (categoriaId is not null) body["categoria_id"] = categoriaId;

        return _api.PutAsync<ServiceItem>($"services/{Uri.EscapeDataString(serviceId)}", body, ct);
    }

    public Task DeactivateAsync(string serviceId, CancellationToken ct = default)
        => _api.DeleteAsync($"services/{Uri.EscapeDataString(serviceId)}", ct);
}
