using Corti.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Corti;

[Serializable]
public record VocabularyChangeGetResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("terms")]
    public IEnumerable<VocabularyChangeTerm> Terms { get; set; } = new List<VocabularyChangeTerm>();

    /// <summary>
    /// The unique identifier of the change event.
    /// </summary>
    [JsonPropertyName("id")]
    public required long Id { get; set; }

    /// <summary>
    /// What kind of change happened.
    /// </summary>
    [JsonPropertyName("action")]
    public required VocabularyChangeEventAction Action { get; set; }

    /// <summary>
    /// The customer the change belongs to.
    /// </summary>
    [JsonPropertyName("customerId")]
    public required string CustomerId { get; set; }

    /// <summary>
    /// The user who made the change.
    /// </summary>
    [JsonPropertyName("userId")]
    public required string UserId { get; set; }

    /// <summary>
    /// Identifies the upload that caused the change, when it was an upload.
    /// </summary>
    [JsonPropertyName("uploadId")]
    public string? UploadId { get; set; }

    /// <summary>
    /// Number of terms added by the change.
    /// </summary>
    [JsonPropertyName("addedCount")]
    public required int AddedCount { get; set; }

    /// <summary>
    /// Number of terms updated by the change.
    /// </summary>
    [JsonPropertyName("updatedCount")]
    public required int UpdatedCount { get; set; }

    /// <summary>
    /// Number of terms removed by the change.
    /// </summary>
    [JsonPropertyName("removedCount")]
    public required int RemovedCount { get; set; }

    /// <summary>
    /// When the change happened.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTime CreatedAt { get; set; }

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
