using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Corti;

[JsonConverter(typeof(VocabularyChangeEventActionSerializer))]
public enum VocabularyChangeEventAction
{
    [EnumMember(Value = "created")]
    Created,

    [EnumMember(Value = "replaced")]
    Replaced,

    [EnumMember(Value = "merged")]
    Merged,

    [EnumMember(Value = "metadata_edited")]
    MetadataEdited,

    [EnumMember(Value = "term_edited")]
    TermEdited,

    [EnumMember(Value = "term_deleted")]
    TermDeleted,

    [EnumMember(Value = "deleted")]
    Deleted,
}

internal class VocabularyChangeEventActionSerializer
    : global::System.Text.Json.Serialization.JsonConverter<VocabularyChangeEventAction>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        VocabularyChangeEventAction
    > _stringToEnum = new()
    {
        { "created", VocabularyChangeEventAction.Created },
        { "replaced", VocabularyChangeEventAction.Replaced },
        { "merged", VocabularyChangeEventAction.Merged },
        { "metadata_edited", VocabularyChangeEventAction.MetadataEdited },
        { "term_edited", VocabularyChangeEventAction.TermEdited },
        { "term_deleted", VocabularyChangeEventAction.TermDeleted },
        { "deleted", VocabularyChangeEventAction.Deleted },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        VocabularyChangeEventAction,
        string
    > _enumToString = new()
    {
        { VocabularyChangeEventAction.Created, "created" },
        { VocabularyChangeEventAction.Replaced, "replaced" },
        { VocabularyChangeEventAction.Merged, "merged" },
        { VocabularyChangeEventAction.MetadataEdited, "metadata_edited" },
        { VocabularyChangeEventAction.TermEdited, "term_edited" },
        { VocabularyChangeEventAction.TermDeleted, "term_deleted" },
        { VocabularyChangeEventAction.Deleted, "deleted" },
    };

    public override VocabularyChangeEventAction Read(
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
        VocabularyChangeEventAction value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override VocabularyChangeEventAction ReadAsPropertyName(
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
        VocabularyChangeEventAction value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
