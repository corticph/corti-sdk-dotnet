using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Corti;

[JsonConverter(typeof(VocabularyTermCategorySerializer))]
public enum VocabularyTermCategory
{
    [EnumMember(Value = "name")]
    Name,

    [EnumMember(Value = "location")]
    Location,

    [EnumMember(Value = "medication")]
    Medication,

    [EnumMember(Value = "procedure")]
    Procedure,

    [EnumMember(Value = "diagnosis")]
    Diagnosis,

    [EnumMember(Value = "equipment")]
    Equipment,

    [EnumMember(Value = "other")]
    Other,
}

internal class VocabularyTermCategorySerializer
    : global::System.Text.Json.Serialization.JsonConverter<VocabularyTermCategory>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        VocabularyTermCategory
    > _stringToEnum = new()
    {
        { "name", VocabularyTermCategory.Name },
        { "location", VocabularyTermCategory.Location },
        { "medication", VocabularyTermCategory.Medication },
        { "procedure", VocabularyTermCategory.Procedure },
        { "diagnosis", VocabularyTermCategory.Diagnosis },
        { "equipment", VocabularyTermCategory.Equipment },
        { "other", VocabularyTermCategory.Other },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        VocabularyTermCategory,
        string
    > _enumToString = new()
    {
        { VocabularyTermCategory.Name, "name" },
        { VocabularyTermCategory.Location, "location" },
        { VocabularyTermCategory.Medication, "medication" },
        { VocabularyTermCategory.Procedure, "procedure" },
        { VocabularyTermCategory.Diagnosis, "diagnosis" },
        { VocabularyTermCategory.Equipment, "equipment" },
        { VocabularyTermCategory.Other, "other" },
    };

    public override VocabularyTermCategory Read(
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
        VocabularyTermCategory value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override VocabularyTermCategory ReadAsPropertyName(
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
        VocabularyTermCategory value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
