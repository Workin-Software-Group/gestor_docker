using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Common;

/// <summary>
/// Envelope de resposta da API Workin: { "data": ..., "meta": { has_more, next_cursor } }
/// </summary>
public sealed class ApiResponse<T>
{
    [JsonPropertyName("data")]
    public T? Data { get; set; }

    [JsonPropertyName("meta")]
    public ApiMeta? Meta { get; set; }
}

public sealed class ApiMeta
{
    [JsonPropertyName("has_more")]
    public bool HasMore { get; set; }

    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; set; }
}
