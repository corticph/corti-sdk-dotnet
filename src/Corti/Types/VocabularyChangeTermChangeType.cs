using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Corti;

[JsonConverter(typeof(VocabularyChangeTermChangeTypeSerializer))]
public enum VocabularyChangeTermChangeType
{
    [EnumMember(Value = "added")]
    Added,

    [EnumMember(Value = "updated")]
    Updated,

    [EnumMember(Value = "removed")]
    Removed,
}

internal class VocabularyChangeTermChangeTypeSerializer
    : global::System.Text.Json.Serialization.JsonConverter<VocabularyChangeTermChangeType>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        VocabularyChangeTermChangeType
    > _stringToEnum = new()
    {
        { "added", VocabularyChangeTermChangeType.Added },
        { "updated", VocabularyChangeTermChangeType.Updated },
        { "removed", VocabularyChangeTermChangeType.Removed },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        VocabularyChangeTermChangeType,
        string
    > _enumToString = new()
    {
        { VocabularyChangeTermChangeType.Added, "added" },
        { VocabularyChangeTermChangeType.Updated, "updated" },
        { VocabularyChangeTermChangeType.Removed, "removed" },
    };

    public override VocabularyChangeTermChangeType Read(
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
        VocabularyChangeTermChangeType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override VocabularyChangeTermChangeType ReadAsPropertyName(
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
        VocabularyChangeTermChangeType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
