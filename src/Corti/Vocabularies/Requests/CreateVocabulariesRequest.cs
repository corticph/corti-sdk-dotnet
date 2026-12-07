using Corti.Core;

namespace Corti;

[Serializable]
public record CreateVocabulariesRequest
{
    public required FileParameter File { get; set; }

    /// <summary>
    /// Optional name for the vocabulary, unique among the project's live vocabularies.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Optional human-readable description of the vocabulary.
    /// </summary>
    public string? Description { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
