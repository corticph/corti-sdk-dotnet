using Corti.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Corti;

[Serializable]
public record VocabularyTermInput : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The written form of the term, as it should appear in transcript output.
    /// </summary>
    [JsonPropertyName("term")]
    public required string Term { get; set; }

    /// <summary>
    /// The language of the term as a BCP 47 code, e.g. `en` or `en-US`. Must be a supported language.
    /// </summary>
    [JsonPropertyName("language")]
    public required string Language { get; set; }

    /// <summary>
    /// The normalized spoken form. Letters and hyphens only, no digits. Provide it for terms with unintuitive pronunciation, such as initialisms; most terms do not need it.
    /// </summary>
    [JsonPropertyName("spokenForm")]
    public string? SpokenForm { get; set; }

    /// <summary>
    /// The kind of term.
    /// </summary>
    [JsonPropertyName("category")]
    public VocabularyTermInputCategory? Category { get; set; }

    /// <summary>
    /// The medical specialty the term belongs to. Matched leniently — casing and separator style are ignored.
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
