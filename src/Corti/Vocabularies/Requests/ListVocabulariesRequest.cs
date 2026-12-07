using Corti.Core;
using global::System.Text.Json.Serialization;

namespace Corti;

[Serializable]
public record ListVocabulariesRequest
{
    /// <summary>
    /// Maximum number of vocabularies to return per page.
    /// </summary>
    [JsonIgnore]
    public int? Limit { get; set; }

    /// <summary>
    /// Opaque pagination cursor from the previous response's `nextCursor`. Omit for the first page.
    /// </summary>
    [JsonIgnore]
    public string? Cursor { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
