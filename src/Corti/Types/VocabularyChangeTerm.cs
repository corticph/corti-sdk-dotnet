using Corti.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Corti;

[Serializable]
public record VocabularyChangeTerm : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Stable hash of the term's identity.
    /// </summary>
    [JsonPropertyName("identityHash")]
    public required string IdentityHash { get; set; }

    /// <summary>
    /// What happened to the term.
    /// </summary>
    [JsonPropertyName("changeType")]
    public required VocabularyChangeTermChangeType ChangeType { get; set; }

    [JsonPropertyName("oldValue")]
    public VocabularyTermValue? OldValue { get; set; }

    [JsonPropertyName("newValue")]
    public VocabularyTermValue? NewValue { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
