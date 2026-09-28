using System.Net;

namespace WorkinGestor.Application.Common;

/// <summary>
/// Lançada quando a API retorna erro (HTTP != 2xx) com o envelope { error: { code, message } }.
/// </summary>
public sealed class ApiException : Exception
{
    public HttpStatusCode StatusCode { get; }
    public string Code { get; }
    public string? Field { get; }

    public ApiException(HttpStatusCode statusCode, string code, string message, string? field = null)
        : base(message)
    {
        StatusCode = statusCode;
        Code = code;
        Field = field;
    }
}
