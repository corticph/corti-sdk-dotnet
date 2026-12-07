using Corti.Core;
using global::System.Text.Json.Serialization;

namespace Corti.Vocabularies;

[Serializable]
public record SearchTermsRequest
{
    /// <summary>
    /// The text to search for.
    /// </summary>
    [JsonIgnore]
    public required string Term { get; set; }

    /// <summary>
    /// Maximum number of hits to return.
    /// </summary>
    [JsonIgnore]
    public int? Limit { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
