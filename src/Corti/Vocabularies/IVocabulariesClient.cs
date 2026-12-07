using Corti.Core;
using Corti.Vocabularies;

namespace Corti;

public partial interface IVocabulariesClient
{
    public ITermsClient Terms { get; }
    public IChangesClient Changes { get; }

    /// <summary>
    /// List the project's live (not deleted) vocabularies, newest first.
    /// </summary>
    Task<Pager<VocabularyMetadata>> ListAsync(
        ListVocabulariesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create a custom vocabulary for the authenticated project from a CSV or TSV upload. The file is validated as a whole — if any row is invalid, nothing is stored and up to 20 row-level errors are returned. Rows that duplicate an identity already in the file are skipped and counted. The vocabulary is fixed to a single language. See the [vocabulary feature](https://docs.corti.ai/stt/vocabulary) for the file format.
    /// </summary>
    WithRawResponseTask<VocabularyUploadResponse> CreateAsync(
        CreateVocabulariesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The active category and domain codes accepted on terms, and the languages a vocabulary may use.
    /// </summary>
    WithRawResponseTask<VocabularyReferenceResponse> GetReferenceAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Vocabulary metadata plus one page of its terms, in definition order.
    /// </summary>
    WithRawResponseTask<VocabularyGetResponse> GetAsync(
        string vocabularyId,
        GetVocabulariesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Replace the vocabulary's entire term set from a CSV or TSV upload. Previous terms are not retained. The diff is recorded in the change log. All rows must match the vocabulary's fixed language.
    /// </summary>
    WithRawResponseTask<VocabularyUploadResponse> ReplaceAsync(
        string vocabularyId,
        ReplaceVocabulariesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Soft delete the vocabulary. Terminal and idempotent — returns 204 now and on every retry. The vocabulary reads 404 everywhere except its change log, and its name is freed for re-creation.
    /// </summary>
    WithRawResponseTask DeleteAsync(
        string vocabularyId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Rename the vocabulary or update its description. A null value clears the field; a no-op patch changes nothing.
    /// </summary>
    WithRawResponseTask<VocabularyMetadata> UpdateAsync(
        string vocabularyId,
        VocabularyPatch request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
