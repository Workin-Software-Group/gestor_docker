namespace WorkinGestor.Application.Categories;

public interface ICategoryService
{
    /// <summary>GET /admin/categories — lista todas as categorias (ativas e inativas).</summary>
    Task<IReadOnlyList<CategoryItem>> ListAllAsync(CancellationToken ct = default);

    /// <summary>POST /categories — cria nova categoria (requer admin).</summary>
    Task<CategoryItem> CreateAsync(string nome, CancellationToken ct = default);

    /// <summary>PUT /categories/{id} — renomeia categoria (requer admin).</summary>
    Task<CategoryItem> RenameAsync(string categoryId, string nome, CancellationToken ct = default);

    /// <summary>DELETE /categories/{id} — desativa a categoria (soft delete).</summary>
    Task DeactivateAsync(string categoryId, CancellationToken ct = default);

    /// <summary>PATCH /categories/{id}/activate — reativa uma categoria desativada.</summary>
    Task<CategoryItem> ActivateAsync(string categoryId, CancellationToken ct = default);
}
