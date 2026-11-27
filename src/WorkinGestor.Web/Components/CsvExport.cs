using System.Text;
using Microsoft.JSInterop;

namespace WorkinGestor.Web.Components;

/// <summary>
/// Monta um CSV (delimitado por ";" — padrão do Excel em pt-BR) e dispara o download via
/// JS interop. Usado pelas telas administrativas que exportam a listagem filtrada atual.
/// </summary>
public static class CsvExport
{
    public static string Build(IReadOnlyList<string> header, IEnumerable<IReadOnlyList<string>> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(';', header.Select(Escape)));
        foreach (var row in rows)
        {
            sb.AppendLine(string.Join(';', row.Select(Escape)));
        }
        return sb.ToString();
    }

    internal static string Escape(string? value)
    {
        value ??= string.Empty;

        // Injeção de fórmula (CSV injection): nome, descrição e motivo vêm de usuários do app. Uma
        // célula começando com = + - @ é executada como fórmula pelo Excel na máquina do admin
        // (ex.: "=HYPERLINK(...)"). O apóstrofo faz o Excel tratar como texto. Valores negativos
        // ("-12,50") continuam números.
        if (value.Length > 0 && IsFormulaStart(value)) value = "'" + value;

        return value.IndexOfAny(new[] { ';', '"', '\n', '\r' }) >= 0
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;
    }

    private static bool IsFormulaStart(string value) => value[0] switch
    {
        '=' or '+' or '@' or '\t' or '\r' => true,
        '-' => value.Length == 1 || !(char.IsDigit(value[1]) || value[1] is ',' or '.'),
        _ => false,
    };

    public static async Task DownloadAsync(IJSRuntime js, string filename, string csvContent)
    {
        // Prefixa BOM UTF-8 pra o Excel abrir acentuação corretamente.
        var bytes = new byte[] { 0xEF, 0xBB, 0xBF }.Concat(Encoding.UTF8.GetBytes(csvContent)).ToArray();
        var base64 = Convert.ToBase64String(bytes);
        await js.InvokeVoidAsync("downloadFileFromBase64", filename, base64, "text/csv");
    }
}
