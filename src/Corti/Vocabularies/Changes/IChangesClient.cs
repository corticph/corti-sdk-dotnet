using Corti;
using Corti.Core;

namespace Corti.Vocabularies;

public partial interface IChangesClient
{
    /// <summary>
    /// The vocabulary's change events, newest first. Readable after the vocabulary is deleted. Optionally filter by the user who made the change.
    /// </summary>
    Task<Pager<VocabularyChangeEvent>> ListAsync(
        string vocabularyId,
        ListChangesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// One change event with its per-term detail.
    /// </summary>
    WithRawResponseTask<VocabularyChangeGetResponse> GetAsync(
        string vocabularyId,
        long changeId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
