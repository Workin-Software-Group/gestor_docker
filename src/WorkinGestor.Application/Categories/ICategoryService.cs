namespace WorkinGestor.Application.Categories;

public interface ICategoryService
{
    /// <summary>GET /categories — lista as categorias ativas (a API não expõe mais as inativas).</summary>
    Task<IReadOnlyList<CategoryItem>> ListAllAsync(CancellationToken ct = default);

    /// <summary>POST /categories — cria nova categoria (requer admin).</summary>
    Task<CategoryItem> CreateAsync(string nome, CancellationToken ct = default);

    /// <summary>PUT /categories/{id} — renomeia categoria (requer admin).</summary>
    Task<CategoryItem> RenameAsync(string categoryId, string nome, CancellationToken ct = default);

    /// <summary>DELETE /categories/{id} — desativa a categoria (soft delete; não há rota para reativar).</summary>
    Task DeactivateAsync(string categoryId, CancellationToken ct = default);
}
