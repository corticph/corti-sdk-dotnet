using Corti.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Corti;

[Serializable]
public record VocabularyUploadResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The unique identifier of the vocabulary.
    /// </summary>
    [JsonPropertyName("vocabularyId")]
    public required string VocabularyId { get; set; }

    /// <summary>
    /// The number of terms stored in the vocabulary.
    /// </summary>
    [JsonPropertyName("termCount")]
    public required int TermCount { get; set; }

    /// <summary>
    /// Rows skipped because their identity already existed in the same upload. Only present when greater than zero.
    /// </summary>
    [JsonPropertyName("skippedDuplicates")]
    public int? SkippedDuplicates { get; set; }

    /// <summary>
    /// The vocabulary is ready to use. Uploads process synchronously.
    /// </summary>
    [JsonPropertyName("status")]
    public required VocabularyUploadResponseStatus Status { get; set; }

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
