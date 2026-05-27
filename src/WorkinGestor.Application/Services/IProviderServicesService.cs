using WorkinGestor.Application.Common;

namespace WorkinGestor.Application.Services;

public interface IProviderServicesService
{
    /// <summary>GET /services?prestador_id=&lt;meu&gt; — lista meus serviços.</summary>
    Task<PagedResult<ServiceItem>> ListMineAsync(int limit = 50, string? cursor = null, CancellationToken ct = default);

    /// <summary>POST /services — cria um novo serviço (categoria deve estar ativa).</summary>
    Task<ServiceItem> CreateAsync(string titulo, string descricao, decimal precoBase, string categoriaId, CancellationToken ct = default);

    /// <summary>PUT /services/{id} — atualiza um serviço meu.</summary>
    Task<ServiceItem> UpdateAsync(string serviceId, string? titulo, string? descricao, decimal? precoBase, string? categoriaId, CancellationToken ct = default);

    /// <summary>DELETE /services/{id} — desativa um serviço (soft delete).</summary>
    Task DeactivateAsync(string serviceId, CancellationToken ct = default);
}
