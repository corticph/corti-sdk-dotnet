using Corti.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Corti;

[Serializable]
public record VocabularyGetResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("terms")]
    public IEnumerable<VocabularyTerm> Terms { get; set; } = new List<VocabularyTerm>();

    /// <summary>
    /// Cursor for the next page. Omitted when the page is the last.
    /// </summary>
    [JsonPropertyName("nextCursor")]
    public string? NextCursor { get; set; }

    /// <summary>
    /// The unique identifier of the vocabulary.
    /// </summary>
    [JsonPropertyName("vocabularyId")]
    public required string VocabularyId { get; set; }

    /// <summary>
    /// The vocabulary's name, unique among the project's live vocabularies. Omitted when unnamed.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The vocabulary's description. Omitted when undescribed.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// The number of terms stored in the vocabulary.
    /// </summary>
    [JsonPropertyName("termCount")]
    public required int TermCount { get; set; }

    /// <summary>
    /// When the vocabulary was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTime CreatedAt { get; set; }

    /// <summary>
    /// When the vocabulary was last changed.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTime UpdatedAt { get; set; }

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
