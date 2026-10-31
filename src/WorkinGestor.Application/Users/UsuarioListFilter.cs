namespace WorkinGestor.Application.Users;

/// <summary>
/// Filtros para GET /admin/users. Todos opcionais.
/// </summary>
public sealed class UsuarioListFilter
{
    /// <summary>Filtra por status ativo (true), inativo (false), ou todos (null).</summary>
    public bool? IsAtivo { get; set; }

    /// <summary>Filtra por tipo: "CLIENTE", "PRESTADOR" ou "AMBOS". Null = todos.</summary>
    public string? TipoUsuario { get; set; }

    /// <summary>Busca parcial (sem case) por nome ou e-mail.</summary>
    public string? Search { get; set; }

    /// <summary>Tamanho da página (máx 100 — limite da API).</summary>
    public int Limit { get; set; } = 10;

    /// <summary>Cursor pra próxima página (vem de meta.next_cursor da resposta anterior).</summary>
    public string? Cursor { get; set; }
}
