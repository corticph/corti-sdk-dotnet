// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Corti.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Corti;

[JsonConverter(typeof(CodesConditionGroupConditionsItem.JsonConverter))]
[Serializable]
public class CodesConditionGroupConditionsItem
{
    private CodesConditionGroupConditionsItem(string type, object? value)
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
    /// Factory method to create a union from a <see cref="Corti.CodesFilterCondition"/> value.
    /// </summary>
    public static CodesConditionGroupConditionsItem FromCodesFilterCondition(
        Corti.CodesFilterCondition value
    ) => new("codesFilterCondition", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Corti.CodesConditionGroup"/> value.
    /// </summary>
    public static CodesConditionGroupConditionsItem FromCodesConditionGroup(
        Corti.CodesConditionGroup value
    ) => new("codesConditionGroup", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "codesFilterCondition"
    /// </summary>
    public bool IsCodesFilterCondition() => Type == "codesFilterCondition";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "codesConditionGroup"
    /// </summary>
    public bool IsCodesConditionGroup() => Type == "codesConditionGroup";

    /// <summary>
    /// Returns the value as a <see cref="Corti.CodesFilterCondition"/> if <see cref="Type"/> is 'codesFilterCondition', otherwise throws an exception.
    /// </summary>
    /// <exception cref="CortiClientException">Thrown when <see cref="Type"/> is not 'codesFilterCondition'.</exception>
    public Corti.CodesFilterCondition AsCodesFilterCondition() =>
        IsCodesFilterCondition()
            ? (Corti.CodesFilterCondition)Value!
            : throw new CortiClientException("Union type is not 'codesFilterCondition'");

    /// <summary>
    /// Returns the value as a <see cref="Corti.CodesConditionGroup"/> if <see cref="Type"/> is 'codesConditionGroup', otherwise throws an exception.
    /// </summary>
    /// <exception cref="CortiClientException">Thrown when <see cref="Type"/> is not 'codesConditionGroup'.</exception>
    public Corti.CodesConditionGroup AsCodesConditionGroup() =>
        IsCodesConditionGroup()
            ? (Corti.CodesConditionGroup)Value!
            : throw new CortiClientException("Union type is not 'codesConditionGroup'");

    /// <summary>
    /// Attempts to cast the value to a <see cref="Corti.CodesFilterCondition"/> and returns true if successful.
    /// </summary>
    public bool TryGetCodesFilterCondition(out Corti.CodesFilterCondition? value)
    {
        if (Type == "codesFilterCondition")
        {
            value = (Corti.CodesFilterCondition)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Corti.CodesConditionGroup"/> and returns true if successful.
    /// </summary>
    public bool TryGetCodesConditionGroup(out Corti.CodesConditionGroup? value)
    {
        if (Type == "codesConditionGroup")
        {
            value = (Corti.CodesConditionGroup)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        Func<Corti.CodesFilterCondition, T> onCodesFilterCondition,
        Func<Corti.CodesConditionGroup, T> onCodesConditionGroup
    )
    {
        return Type switch
        {
            "codesFilterCondition" => onCodesFilterCondition(AsCodesFilterCondition()),
            "codesConditionGroup" => onCodesConditionGroup(AsCodesConditionGroup()),
            _ => throw new CortiClientException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        Action<Corti.CodesFilterCondition> onCodesFilterCondition,
        Action<Corti.CodesConditionGroup> onCodesConditionGroup
    )
    {
        switch (Type)
        {
            case "codesFilterCondition":
                onCodesFilterCondition(AsCodesFilterCondition());
                break;
            case "codesConditionGroup":
                onCodesConditionGroup(AsCodesConditionGroup());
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
        if (obj is not CodesConditionGroupConditionsItem other)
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

    public static implicit operator CodesConditionGroupConditionsItem(
        Corti.CodesFilterCondition value
    ) => new("codesFilterCondition", value);

    public static implicit operator CodesConditionGroupConditionsItem(
        Corti.CodesConditionGroup value
    ) => new("codesConditionGroup", value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<CodesConditionGroupConditionsItem>
    {
        public override CodesConditionGroupConditionsItem? Read(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                var document = JsonDocument.ParseValue(ref reader);

                var types = new (string Key, System.Type Type)[]
                {
                    ("codesFilterCondition", typeof(Corti.CodesFilterCondition)),
                    ("codesConditionGroup", typeof(Corti.CodesConditionGroup)),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            CodesConditionGroupConditionsItem result = new(key, value);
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
                $"Cannot deserialize JSON token {reader.TokenType} into CodesConditionGroupConditionsItem"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            CodesConditionGroupConditionsItem value,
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
                obj => JsonSerializer.Serialize(writer, obj, options)
            );
        }

        public override CodesConditionGroupConditionsItem ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            CodesConditionGroupConditionsItem result = new("string", stringValue);
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CodesConditionGroupConditionsItem value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }
    }
}
