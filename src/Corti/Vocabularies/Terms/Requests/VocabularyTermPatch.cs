using Corti.Core;
using global::System.Text.Json.Serialization;

namespace Corti.Vocabularies;

[Serializable]
public record VocabularyTermPatch
{
    /// <summary>
    /// The new written form of the term.
    /// </summary>
    [JsonPropertyName("term")]
    public string? Term { get; set; }

    /// <summary>
    /// The new language of the term.
    /// </summary>
    [JsonPropertyName("language")]
    public string? Language { get; set; }

    /// <summary>
    /// The new normalized spoken form.
    /// </summary>
    [JsonPropertyName("spokenForm")]
    public string? SpokenForm { get; set; }

    /// <summary>
    /// The new category.
    /// </summary>
    [JsonPropertyName("category")]
    public string? Category { get; set; }

    /// <summary>
    /// The new medical specialty.
    /// </summary>
    [JsonPropertyName("domain")]
    public string? Domain { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
