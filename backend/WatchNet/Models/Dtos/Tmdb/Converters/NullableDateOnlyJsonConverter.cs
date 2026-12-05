using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WatchNet.Models.Dtos.Tmdb.Converters;

public sealed class NullableDateOnlyJsonConverter : JsonConverter<DateOnly?>
{
    private const string DateFormat = "yyyy-MM-dd";

    public override DateOnly? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        if (reader.TokenType == JsonTokenType.Null)
            return null;

        if (reader.TokenType != JsonTokenType.String)
        {
            reader.Skip();
            return null;
        }

        var raw = reader.GetString();
        if (string.IsNullOrWhiteSpace(raw))
            return null;

        if (
            DateOnly.TryParseExact(
                raw,
                DateFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var exactDate
            )
        )
        {
            return exactDate;
        }

        return DateOnly.TryParse(
            raw,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var parsedDate
        )
            ? parsedDate
            : null;
    }

    public override void Write(
        Utf8JsonWriter writer,
        DateOnly? value,
        JsonSerializerOptions options
    )
    {
        if (value is null)
        {
            writer.WriteNullValue();
            return;
        }

        writer.WriteStringValue(value.Value.ToString(DateFormat, CultureInfo.InvariantCulture));
    }
}

