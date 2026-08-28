using System.Text.Json;
using System.Text.Json.Serialization;

namespace WorkinGestor.Infrastructure.Api;

/// <summary>
/// Converte números JSON para int mesmo quando a API retorna floats (ex.: 5.0 no lugar de 5),
/// strings ("5") ou null. System.Text.Json é estrito por padrão e lança exceção nesses casos.
///
/// Use com [JsonConverter(typeof(FlexIntJsonConverter))] em propriedades int.
/// Para int?, use FlexNullableIntJsonConverter.
/// </summary>
internal sealed class FlexIntJsonConverter : JsonConverter<int>
{
    public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Number:
                if (reader.TryGetInt32(out var i)) return i;
                if (reader.TryGetDouble(out var d)) return (int)Math.Round(d);
                return 0;

            case JsonTokenType.String:
                var s = reader.GetString();
                if (string.IsNullOrEmpty(s)) return 0;
                if (int.TryParse(s, out var si)) return si;
                if (double.TryParse(s, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var sd))
                    return (int)Math.Round(sd);
                return 0;

            case JsonTokenType.Null:
            case JsonTokenType.None:
                return 0;

            case JsonTokenType.True:
                return 1;

            case JsonTokenType.False:
                return 0;

            default:
                // Lê e descarta o token pra não quebrar o parser
                reader.Skip();
                return 0;
        }
    }

    public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
        => writer.WriteNumberValue(value);
}

internal sealed class FlexNullableIntJsonConverter : JsonConverter<int?>
{
    public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null:
            case JsonTokenType.None:
                return null;

            case JsonTokenType.Number:
                if (reader.TryGetInt32(out var i)) return i;
                if (reader.TryGetDouble(out var d)) return (int)Math.Round(d);
                return null;

            case JsonTokenType.String:
                var s = reader.GetString();
                if (string.IsNullOrEmpty(s)) return null;
                if (int.TryParse(s, out var si)) return si;
                if (double.TryParse(s, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var sd))
                    return (int)Math.Round(sd);
                return null;

            default:
                reader.Skip();
                return null;
        }
    }

    public override void Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options)
    {
        if (value.HasValue) writer.WriteNumberValue(value.Value);
        else writer.WriteNullValue();
    }
}

internal sealed class FlexDecimalJsonConverter : JsonConverter<decimal>
{
    public override decimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Number:
                return reader.GetDecimal();

            case JsonTokenType.String:
                var s = reader.GetString();
                if (string.IsNullOrEmpty(s)) return 0m;
                return decimal.TryParse(s, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var d) ? d : 0m;

            case JsonTokenType.Null:
            case JsonTokenType.None:
                return 0m;

            default:
                reader.Skip();
                return 0m;
        }
    }

    public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options)
        => writer.WriteNumberValue(value);
}
