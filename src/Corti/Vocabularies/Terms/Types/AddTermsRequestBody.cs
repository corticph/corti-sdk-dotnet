// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Corti;
using Corti.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Corti.Vocabularies;

[JsonConverter(typeof(AddTermsRequestBody.JsonConverter))]
[Serializable]
public class AddTermsRequestBody
{
    private AddTermsRequestBody(string type, object? value)
    {
        Type = type;
        Value = value;
    }

    /// <summary>
    /// Type discriminator
    /// </summary>
    [JsonIgnore]
    public string Type { get; internal set; }

    /// <summary>
    /// Union value
    /// </summary>
    [JsonIgnore]
    public object? Value { get; internal set; }

    /// <summary>
    /// Factory method to create a union from a Corti.VocabularyTermsWrapper value.
    /// </summary>
    public static AddTermsRequestBody FromVocabularyTermsWrapper(
        Corti.VocabularyTermsWrapper value
    ) => new("vocabularyTermsWrapper", value);

    /// <summary>
    /// Factory method to create a union from a IEnumerable<VocabularyTermInput> value.
    /// </summary>
    public static AddTermsRequestBody FromListOfVocabularyTermInput(
        IEnumerable<VocabularyTermInput> value
    ) => new("list", value);

    /// <summary>
    /// Factory method to create a union from a Corti.VocabularyTermInput value.
    /// </summary>
    public static AddTermsRequestBody FromVocabularyTermInput(Corti.VocabularyTermInput value) =>
        new("vocabularyTermInput", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "vocabularyTermsWrapper"
    /// </summary>
    public bool IsVocabularyTermsWrapper() => Type == "vocabularyTermsWrapper";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "list"
    /// </summary>
    public bool IsListOfVocabularyTermInput() => Type == "list";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "vocabularyTermInput"
    /// </summary>
    public bool IsVocabularyTermInput() => Type == "vocabularyTermInput";

    /// <summary>
    /// Returns the value as a <see cref="Corti.VocabularyTermsWrapper"/> if <see cref="Type"/> is 'vocabularyTermsWrapper', otherwise throws an exception.
    /// </summary>
    /// <exception cref="CortiClientException">Thrown when <see cref="Type"/> is not 'vocabularyTermsWrapper'.</exception>
    public Corti.VocabularyTermsWrapper AsVocabularyTermsWrapper() =>
        IsVocabularyTermsWrapper()
            ? (Corti.VocabularyTermsWrapper)Value!
            : throw new CortiClientException("Union type is not 'vocabularyTermsWrapper'");

    /// <summary>
    /// Returns the value as a <see cref="IEnumerable<VocabularyTermInput>"/> if <see cref="Type"/> is 'list', otherwise throws an exception.
    /// </summary>
    /// <exception cref="CortiClientException">Thrown when <see cref="Type"/> is not 'list'.</exception>
    public IEnumerable<VocabularyTermInput> AsListOfVocabularyTermInput() =>
        IsListOfVocabularyTermInput()
            ? (IEnumerable<VocabularyTermInput>)Value!
            : throw new CortiClientException("Union type is not 'list'");

    /// <summary>
    /// Returns the value as a <see cref="Corti.VocabularyTermInput"/> if <see cref="Type"/> is 'vocabularyTermInput', otherwise throws an exception.
    /// </summary>
    /// <exception cref="CortiClientException">Thrown when <see cref="Type"/> is not 'vocabularyTermInput'.</exception>
    public Corti.VocabularyTermInput AsVocabularyTermInput() =>
        IsVocabularyTermInput()
            ? (Corti.VocabularyTermInput)Value!
            : throw new CortiClientException("Union type is not 'vocabularyTermInput'");

    /// <summary>
    /// Attempts to cast the value to a <see cref="Corti.VocabularyTermsWrapper"/> and returns true if successful.
    /// </summary>
    public bool TryGetVocabularyTermsWrapper(out Corti.VocabularyTermsWrapper? value)
    {
        if (Type == "vocabularyTermsWrapper")
        {
            value = (Corti.VocabularyTermsWrapper)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="IEnumerable<VocabularyTermInput>"/> and returns true if successful.
    /// </summary>
    public bool TryGetListOfVocabularyTermInput(out IEnumerable<VocabularyTermInput>? value)
    {
        if (Type == "list")
        {
            value = (IEnumerable<VocabularyTermInput>)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Corti.VocabularyTermInput"/> and returns true if successful.
    /// </summary>
    public bool TryGetVocabularyTermInput(out Corti.VocabularyTermInput? value)
    {
        if (Type == "vocabularyTermInput")
        {
            value = (Corti.VocabularyTermInput)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        Func<Corti.VocabularyTermsWrapper, T> onVocabularyTermsWrapper,
        Func<IEnumerable<VocabularyTermInput>, T> onListOfVocabularyTermInput,
        Func<Corti.VocabularyTermInput, T> onVocabularyTermInput
    )
    {
        return Type switch
        {
            "vocabularyTermsWrapper" => onVocabularyTermsWrapper(AsVocabularyTermsWrapper()),
            "list" => onListOfVocabularyTermInput(AsListOfVocabularyTermInput()),
            "vocabularyTermInput" => onVocabularyTermInput(AsVocabularyTermInput()),
            _ => throw new CortiClientException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        Action<Corti.VocabularyTermsWrapper> onVocabularyTermsWrapper,
        Action<IEnumerable<VocabularyTermInput>> onListOfVocabularyTermInput,
        Action<Corti.VocabularyTermInput> onVocabularyTermInput
    )
    {
        switch (Type)
        {
            case "vocabularyTermsWrapper":
                onVocabularyTermsWrapper(AsVocabularyTermsWrapper());
                break;
            case "list":
                onListOfVocabularyTermInput(AsListOfVocabularyTermInput());
                break;
            case "vocabularyTermInput":
                onVocabularyTermInput(AsVocabularyTermInput());
                break;
            default:
                throw new CortiClientException($"Unknown union type: {Type}");
        }
    }

    public override int GetHashCode()
    {
        unchecked
        {
            var hashCode = Type.GetHashCode();
            if (Value != null)
            {
                hashCode = (hashCode * 397) ^ Value.GetHashCode();
            }
            return hashCode;
        }
    }

    public override bool Equals(object? obj)
    {
        if (obj is null)
            return false;
        if (ReferenceEquals(this, obj))
            return true;
        if (obj is not AddTermsRequestBody other)
            return false;

        // Compare type discriminators
        if (Type != other.Type)
            return false;

        // Compare values using EqualityComparer for deep comparison
        return System.Collections.Generic.EqualityComparer<object?>.Default.Equals(
            Value,
            other.Value
        );
    }

    public override string ToString() => JsonUtils.Serialize(this);

    public static implicit operator AddTermsRequestBody(Corti.VocabularyTermsWrapper value) =>
        new("vocabularyTermsWrapper", value);

    public static implicit operator AddTermsRequestBody(Corti.VocabularyTermInput value) =>
        new("vocabularyTermInput", value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<AddTermsRequestBody>
    {
        public override AddTermsRequestBody? Read(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            if (reader.TokenType == JsonTokenType.StartArray)
            {
                var document = JsonDocument.ParseValue(ref reader);

                var types = new (string Key, System.Type Type)[]
                {
                    ("list", typeof(IEnumerable<VocabularyTermInput>)),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            AddTermsRequestBody result = new(key, value);
                            return result;
                        }
                    }
                    catch (JsonException)
                    {
                        // Try next type;
                    }
                }
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                var document = JsonDocument.ParseValue(ref reader);

                var types = new (string Key, System.Type Type)[]
                {
                    ("vocabularyTermsWrapper", typeof(Corti.VocabularyTermsWrapper)),
                    ("vocabularyTermInput", typeof(Corti.VocabularyTermInput)),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            AddTermsRequestBody result = new(key, value);
                            return result;
                        }
                    }
                    catch (JsonException)
                    {
                        // Try next type;
                    }
                }
            }

            throw new JsonException(
                $"Cannot deserialize JSON token {reader.TokenType} into AddTermsRequestBody"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            AddTermsRequestBody value,
            JsonSerializerOptions options
        )
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            value.Visit(
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options)
            );
        }

        public override AddTermsRequestBody ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            AddTermsRequestBody result = new("string", stringValue);
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            AddTermsRequestBody value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }
    }
}
