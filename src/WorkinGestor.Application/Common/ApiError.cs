using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Common;

/// <summary>
/// Envelope de erro da API Workin: { "error": { code, message, field } }
/// </summary>
public sealed class ApiErrorEnvelope
{
    [JsonPropertyName("error")]
    public ApiError? Error { get; set; }
}

public sealed class ApiError
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = string.Empty;

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("field")]
    public string? Field { get; set; }
}
