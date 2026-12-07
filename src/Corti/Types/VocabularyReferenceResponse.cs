using Corti.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Corti;

[Serializable]
public record VocabularyReferenceResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The active category codes accepted on terms.
    /// </summary>
    [JsonPropertyName("categories")]
    public IEnumerable<string> Categories { get; set; } = new List<string>();

    /// <summary>
    /// The active medical specialty codes accepted on terms.
    /// </summary>
    [JsonPropertyName("domains")]
    public IEnumerable<string> Domains { get; set; } = new List<string>();

    /// <summary>
    /// The languages a vocabulary may use, as BCP 47 codes.
    /// </summary>
    [JsonPropertyName("supportedLanguages")]
    public IEnumerable<string> SupportedLanguages { get; set; } = new List<string>();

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
