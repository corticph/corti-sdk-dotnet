using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Corti;

[JsonConverter(typeof(StreamFormattingRomanNumeralsSerializer))]
public enum StreamFormattingRomanNumerals
{
    [EnumMember(Value = "upper")]
    Upper,

    [EnumMember(Value = "lower")]
    Lower,

    [EnumMember(Value = "as_dictated")]
    AsDictated,
}

internal class StreamFormattingRomanNumeralsSerializer
    : global::System.Text.Json.Serialization.JsonConverter<StreamFormattingRomanNumerals>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        StreamFormattingRomanNumerals
    > _stringToEnum = new()
    {
        { "upper", StreamFormattingRomanNumerals.Upper },
        { "lower", StreamFormattingRomanNumerals.Lower },
        { "as_dictated", StreamFormattingRomanNumerals.AsDictated },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        StreamFormattingRomanNumerals,
        string
    > _enumToString = new()
    {
        { StreamFormattingRomanNumerals.Upper, "upper" },
        { StreamFormattingRomanNumerals.Lower, "lower" },
        { StreamFormattingRomanNumerals.AsDictated, "as_dictated" },
    };

    public override StreamFormattingRomanNumerals Read(
        ref global::System.Text.Json.Utf8JsonReader reader,
        global::System.Type typeToConvert,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        var stringValue =
            reader.GetString()
            ?? throw new global::System.Exception("The JSON value could not be read as a string.");
        return _stringToEnum.TryGetValue(stringValue, out var enumValue) ? enumValue : default;
    }

    public override void Write(
        global::System.Text.Json.Utf8JsonWriter writer,
        StreamFormattingRomanNumerals value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override StreamFormattingRomanNumerals ReadAsPropertyName(
        ref global::System.Text.Json.Utf8JsonReader reader,
        global::System.Type typeToConvert,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        var stringValue =
            reader.GetString()
            ?? throw new global::System.Exception(
                "The JSON property name could not be read as a string."
            );
        return _stringToEnum.TryGetValue(stringValue, out var enumValue) ? enumValue : default;
    }

    public override void WriteAsPropertyName(
        global::System.Text.Json.Utf8JsonWriter writer,
        StreamFormattingRomanNumerals value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
