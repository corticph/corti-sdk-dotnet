using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Corti;

[JsonConverter(typeof(TranscribeFormattingRomanNumeralsSerializer))]
public enum TranscribeFormattingRomanNumerals
{
    [EnumMember(Value = "upper")]
    Upper,

    [EnumMember(Value = "lower")]
    Lower,

    [EnumMember(Value = "as_dictated")]
    AsDictated,
}

internal class TranscribeFormattingRomanNumeralsSerializer
    : global::System.Text.Json.Serialization.JsonConverter<TranscribeFormattingRomanNumerals>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        TranscribeFormattingRomanNumerals
    > _stringToEnum = new()
    {
        { "upper", TranscribeFormattingRomanNumerals.Upper },
        { "lower", TranscribeFormattingRomanNumerals.Lower },
        { "as_dictated", TranscribeFormattingRomanNumerals.AsDictated },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        TranscribeFormattingRomanNumerals,
        string
    > _enumToString = new()
    {
        { TranscribeFormattingRomanNumerals.Upper, "upper" },
        { TranscribeFormattingRomanNumerals.Lower, "lower" },
        { TranscribeFormattingRomanNumerals.AsDictated, "as_dictated" },
    };

    public override TranscribeFormattingRomanNumerals Read(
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
        TranscribeFormattingRomanNumerals value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override TranscribeFormattingRomanNumerals ReadAsPropertyName(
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
        TranscribeFormattingRomanNumerals value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
