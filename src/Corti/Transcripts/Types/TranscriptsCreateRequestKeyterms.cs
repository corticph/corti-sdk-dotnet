using Corti.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Corti;

/// <summary>
/// Define words, terms, and phrases to be recognized by Corti speech-to-text. Especially useful for proper nouns (e.g., surnames), but also supportive of words not being recognized consistently.
/// </summary>
[Serializable]
public record TranscriptsCreateRequestKeyterms : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Ordered list of words to be recognized. Configuration is case sensitive and limited to 1,000 key terms per stream.
    /// </summary>
    [JsonPropertyName("terms")]
    public IEnumerable<TranscriptsCreateRequestKeytermsTermsItem>? Terms { get; set; }

    /// <summary>
    /// ID of a persistent custom vocabulary to bias recognition with its stored terms. Optional. When both `vocabularyId` and `terms` are provided, both are applied — the term lists are merged at request time. The combined list is capped at 1,000 terms: past the cap, a warning is returned and the first 1,000 terms are used (vocabulary order, then term order). The vocabulary must exist and belong to the authenticated project. See the [vocabulary feature](https://docs.corti.ai/stt/vocabulary) for creating and managing vocabularies.
    /// </summary>
    [JsonPropertyName("vocabularyId")]
    public string? VocabularyId { get; set; }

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
