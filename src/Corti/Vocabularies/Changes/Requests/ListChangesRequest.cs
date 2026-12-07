using Corti.Core;
using global::System.Text.Json.Serialization;

namespace Corti.Vocabularies;

[Serializable]
public record ListChangesRequest
{
    /// <summary>
    /// Only return changes made by this user.
    /// </summary>
    [JsonIgnore]
    public string? UserId { get; set; }

    /// <summary>
    /// Maximum number of changes to return per page.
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
