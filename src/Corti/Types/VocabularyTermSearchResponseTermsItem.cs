using Corti.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Corti;

[Serializable]
public record VocabularyTermSearchResponseTermsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Match quality between 0 and 1. Best match first.
    /// </summary>
    [JsonPropertyName("score")]
    public double? Score { get; set; }

    /// <summary>
    /// The unique identifier of the term.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The written form of the term, as it should appear in transcript output.
    /// </summary>
    [JsonPropertyName("term")]
    public required string Term { get; set; }

    /// <summary>
    /// The language of the term as a canonical BCP 47 code.
    /// </summary>
    [JsonPropertyName("language")]
    public required string Language { get; set; }

    /// <summary>
    /// The normalized spoken form used for pronunciation guidance. Initialisms use hyphens between pronounced letters (e.g. `C-P-R`); acronyms are not hyphenated (e.g. `NASA`); digits are spelled out (e.g. `C-O-two`). Omitted when unset — the written form is used for biasing.
    /// </summary>
    [JsonPropertyName("spokenForm")]
    public string? SpokenForm { get; set; }

    /// <summary>
    /// The kind of term. Omitted when unset.
    /// </summary>
    [JsonPropertyName("category")]
    public VocabularyTermCategory? Category { get; set; }

    /// <summary>
    /// The medical specialty the term belongs to. Valid values are listed by [Get Vocabulary Reference Values](/api-reference/vocabulary/get-vocabulary-reference-values). Omitted when unset.
    /// </summary>
    [JsonPropertyName("domain")]
    public string? Domain { get; set; }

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
