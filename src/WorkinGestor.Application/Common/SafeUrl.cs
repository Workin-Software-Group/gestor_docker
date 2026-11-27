namespace WorkinGestor.Application.Common;

/// <summary>
/// URLs que vêm da API (mídia de portfólio, anexos de KYC) foram enviadas por usuários do app e
/// vão parar em href/src/iframe no Gestor. O Blazor não filtra esquema: um "javascript:..." num
/// href rodaria no navegador do admin ao clicar. Só http(s) passa.
/// </summary>
public static class SafeUrl
{
    public static string? HttpOnly(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;
        return Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)
               && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
            ? uri.ToString()
            : null;
    }
}
