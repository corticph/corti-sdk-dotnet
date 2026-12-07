using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Corti;

[JsonConverter(typeof(VocabularyUploadResponseStatusSerializer))]
public enum VocabularyUploadResponseStatus
{
    [EnumMember(Value = "ready")]
    Ready,
}

internal class VocabularyUploadResponseStatusSerializer
    : global::System.Text.Json.Serialization.JsonConverter<VocabularyUploadResponseStatus>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        VocabularyUploadResponseStatus
    > _stringToEnum = new() { { "ready", VocabularyUploadResponseStatus.Ready } };

    private static readonly global::System.Collections.Generic.Dictionary<
        VocabularyUploadResponseStatus,
        string
    > _enumToString = new() { { VocabularyUploadResponseStatus.Ready, "ready" } };

    public override VocabularyUploadResponseStatus Read(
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
        VocabularyUploadResponseStatus value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override VocabularyUploadResponseStatus ReadAsPropertyName(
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
        VocabularyUploadResponseStatus value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
