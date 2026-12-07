using Corti;

namespace Corti.Vocabularies;

public partial interface ITermsClient
{
    /// <summary>
    /// Fuzzy search the vocabulary's terms. Matching is normalized (case and separator style ignored) and hits are returned best match first.
    /// </summary>
    WithRawResponseTask<VocabularyTermSearchResponse> SearchAsync(
        string vocabularyId,
        SearchTermsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Add terms to the vocabulary from a CSV or TSV upload or a JSON body. Additive — terms whose identity already exists (in the vocabulary or earlier in the request) are skipped and counted, never errors. Rejected with `vocabulary_full` past the 1,000-term cap and `language_mismatch` if the terms would mix languages.
    /// </summary>
    WithRawResponseTask<VocabularyUploadResponse> AddAsync(
        string vocabularyId,
        AddTermsRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete one term from the vocabulary. Idempotent — returns 204 whether or not the term was still present.
    /// </summary>
    WithRawResponseTask DeleteAsync(
        string vocabularyId,
        string termId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update one term. Merge-patch semantics — omitted fields are unchanged, optional fields set to null are cleared, a no-op patch changes nothing. Rejected if the update would collide with another term's identity.
    /// </summary>
    WithRawResponseTask<VocabularyTerm> UpdateAsync(
        string vocabularyId,
        string termId,
        VocabularyTermPatch request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
