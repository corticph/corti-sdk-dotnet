using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Corti;

[JsonConverter(typeof(CodesPredictRequestXCortiRetentionPolicySerializer))]
public enum CodesPredictRequestXCortiRetentionPolicy
{
    [EnumMember(Value = "none")]
    None,
}

internal class CodesPredictRequestXCortiRetentionPolicySerializer
    : global::System.Text.Json.Serialization.JsonConverter<CodesPredictRequestXCortiRetentionPolicy>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        CodesPredictRequestXCortiRetentionPolicy
    > _stringToEnum = new() { { "none", CodesPredictRequestXCortiRetentionPolicy.None } };

    private static readonly global::System.Collections.Generic.Dictionary<
        CodesPredictRequestXCortiRetentionPolicy,
        string
    > _enumToString = new() { { CodesPredictRequestXCortiRetentionPolicy.None, "none" } };

    public override CodesPredictRequestXCortiRetentionPolicy Read(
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
        CodesPredictRequestXCortiRetentionPolicy value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override CodesPredictRequestXCortiRetentionPolicy ReadAsPropertyName(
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
        CodesPredictRequestXCortiRetentionPolicy value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
