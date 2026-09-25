using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WorkinGestor.Infrastructure.Api;

/// <summary>
/// A API grava todos os horários em UTC (Postgres/Supabase em UTC + <c>datetime.utcnow()</c> no
/// backend), mas serializa sem o sufixo "Z" — ex.: "2026-09-24T17:30:00". O System.Text.Json lê
/// isso como <see cref="DateTimeKind.Unspecified"/> e as telas exibiam o horário 3h adiantado
/// (fuso de Brasília). Este converter assume UTC quando não há fuso e entrega o horário local.
///
/// Datas sem horário (ex.: "2026-09-21", início de semana nas métricas) NÃO são convertidas:
/// representam um dia do calendário, e converter viraria 21h do dia anterior.
/// </summary>
internal sealed class UtcDateTimeJsonConverter : JsonConverter<DateTime>
{
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
            throw new JsonException($"Esperava data em texto, veio {reader.TokenType}.");

        return Parse(reader.GetString()!);
    }

    // Escrita inalterada em relação ao padrão do System.Text.Json.
    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        => writer.WriteStringValue(value);

    internal static DateTime Parse(string text)
    {
        // Só data ("yyyy-MM-dd"): dia de calendário, sem fuso a converter.
        if (text.Length <= 10)
            return DateTime.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);

        // Com "Z"/offset, respeita o que veio; sem fuso, assume UTC. Em ambos os casos vira local.
        return DateTime.Parse(
                text, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal)
            .ToLocalTime();
    }
}

/// <summary>Versão anulável de <see cref="UtcDateTimeJsonConverter"/>.</summary>
internal sealed class UtcNullableDateTimeJsonConverter : JsonConverter<DateTime?>
{
    public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null) return null;
        if (reader.TokenType != JsonTokenType.String)
            throw new JsonException($"Esperava data em texto, veio {reader.TokenType}.");

        var text = reader.GetString();
        return string.IsNullOrWhiteSpace(text) ? null : UtcDateTimeJsonConverter.Parse(text);
    }

    public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
    {
        if (value is null) writer.WriteNullValue();
        else writer.WriteStringValue(value.Value);
    }
}
