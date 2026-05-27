using System.Text.Json;
using System.Text.Json.Serialization;

namespace WorkinGestor.Infrastructure.Api;

/// <summary>
/// Converte números JSON para int mesmo quando a API retorna floats (ex.: 5.0 no lugar de 5).
/// System.Text.Json é estrito por padrão e lança exceção nesses casos.
/// </summary>
internal sealed class FlexIntJsonConverter : JsonConverter<int>
{
    public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Number)
        {
            if (reader.TryGetInt32(out var i)) return i;
            if (reader.TryGetDouble(out var d)) return (int)Math.Round(d);
        }
        throw new JsonException($"Não foi possível converter '{reader.TokenType}' para Int32.");
    }

    public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
        => writer.WriteNumberValue(value);
}

internal sealed class FlexNullableIntJsonConverter : JsonConverter<int?>
{
    public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null) return null;
        if (reader.TokenType == JsonTokenType.Number)
        {
            if (reader.TryGetInt32(out var i)) return i;
            if (reader.TryGetDouble(out var d)) return (int)Math.Round(d);
        }
        throw new JsonException($"Não foi possível converter '{reader.TokenType}' para Int32?.");
    }

    public override void Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options)
    {
        if (value.HasValue) writer.WriteNumberValue(value.Value);
        else writer.WriteNullValue();
    }
}
