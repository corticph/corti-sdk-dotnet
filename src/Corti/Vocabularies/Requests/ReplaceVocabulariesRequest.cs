using Corti.Core;

namespace Corti;

[Serializable]
public record ReplaceVocabulariesRequest
{
    public required FileParameter File { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
