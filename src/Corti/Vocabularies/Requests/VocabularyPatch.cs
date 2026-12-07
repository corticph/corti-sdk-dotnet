using Corti.Core;
using global::System.Text.Json.Serialization;

namespace Corti;

[Serializable]
public record VocabularyPatch
{
    /// <summary>
    /// The new name for the vocabulary. Null clears the name.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The new description for the vocabulary. Null clears the description.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
