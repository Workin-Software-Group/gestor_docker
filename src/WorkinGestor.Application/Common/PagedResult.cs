namespace WorkinGestor.Application.Common;

/// <summary>
/// Resultado paginado (cursor-based) — usado por listagens da API.
/// </summary>
public sealed class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();
    public bool HasMore { get; init; }
    public string? NextCursor { get; init; }
}
