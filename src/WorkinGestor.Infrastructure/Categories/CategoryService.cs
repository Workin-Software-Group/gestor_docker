using WorkinGestor.Application.Categories;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Categories;

internal sealed class CategoryService : ICategoryService
{
    private readonly WorkinApiClient _api;

    public CategoryService(WorkinApiClient api)
    {
        _api = api;
    }

    public async Task<IReadOnlyList<CategoryItem>> ListAllAsync(CancellationToken ct = default)
    {
        // GET /admin/categories retorna { data: [...] } sem meta. Pegamos só o array.
        var list = await _api.GetAsync<List<CategoryItem>>("admin/categories", ct);
        return list;
    }

    public Task<CategoryItem> CreateAsync(string nome, CancellationToken ct = default)
        => _api.PostAsync<CategoryItem>("categories", new { nome }, ct);

    public Task<CategoryItem> RenameAsync(string categoryId, string nome, CancellationToken ct = default)
        => _api.PutAsync<CategoryItem>($"categories/{Uri.EscapeDataString(categoryId)}", new { nome }, ct);

    public Task DeactivateAsync(string categoryId, CancellationToken ct = default)
        => _api.DeleteAsync($"categories/{Uri.EscapeDataString(categoryId)}", ct);

    public Task<CategoryItem> ActivateAsync(string categoryId, CancellationToken ct = default)
        => _api.PatchAsync<CategoryItem>($"categories/{Uri.EscapeDataString(categoryId)}/activate", null, ct);
}
