using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Corti;

[JsonConverter(typeof(VocabularyTermInputCategorySerializer))]
public enum VocabularyTermInputCategory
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

internal class VocabularyTermInputCategorySerializer
    : global::System.Text.Json.Serialization.JsonConverter<VocabularyTermInputCategory>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        VocabularyTermInputCategory
    > _stringToEnum = new()
    {
        { "name", VocabularyTermInputCategory.Name },
        { "location", VocabularyTermInputCategory.Location },
        { "medication", VocabularyTermInputCategory.Medication },
        { "procedure", VocabularyTermInputCategory.Procedure },
        { "diagnosis", VocabularyTermInputCategory.Diagnosis },
        { "equipment", VocabularyTermInputCategory.Equipment },
        { "other", VocabularyTermInputCategory.Other },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        VocabularyTermInputCategory,
        string
    > _enumToString = new()
    {
        { VocabularyTermInputCategory.Name, "name" },
        { VocabularyTermInputCategory.Location, "location" },
        { VocabularyTermInputCategory.Medication, "medication" },
        { VocabularyTermInputCategory.Procedure, "procedure" },
        { VocabularyTermInputCategory.Diagnosis, "diagnosis" },
        { VocabularyTermInputCategory.Equipment, "equipment" },
        { VocabularyTermInputCategory.Other, "other" },
    };

    public override VocabularyTermInputCategory Read(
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
        VocabularyTermInputCategory value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override VocabularyTermInputCategory ReadAsPropertyName(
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
        VocabularyTermInputCategory value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
