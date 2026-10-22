namespace WorkinGestor.Web.Components;

/// <summary>
/// Último estado de cada tela (dados, filtro e página) enquanto o circuito do navegador estiver
/// aberto. Cada chamada à API leva mais de 1 s, então ao voltar para uma tela ela aparece na hora
/// com o que já tinha e só depois atualiza em segundo plano, em vez de começar vazia.
/// </summary>
public sealed class PageStateCache
{
    private readonly Dictionary<string, object> _states = new();

    public bool TryGet<T>(string key, out T state) where T : class
    {
        if (_states.TryGetValue(key, out var value) && value is T typed)
        {
            state = typed;
            return true;
        }
        state = null!;
        return false;
    }

    public void Set(string key, object state) => _states[key] = state;

    /// <summary>Descarta tudo — chamado ao sair, para a próxima sessão na mesma aba não ver dados antigos.</summary>
    public void Clear() => _states.Clear();
}

/// <summary>Estado de uma tela de listagem paginada por cursor.</summary>
public sealed record ListSnapshot<TItem, TFilter>(
    TFilter Filter,
    List<TItem> Items,
    bool HasMore,
    string? NextCursor,
    int PageIndex,
    Stack<string?> History);
