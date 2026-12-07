using Corti.Core;
using global::System.Text.Json.Serialization;

namespace Corti;

[Serializable]
public record CodesGeneralPredictRequest
{
    /// <summary>
    /// With the optional header `X-Corti-Retention-Policy: none`, the API processes the request as expected, but does not retain data. Endpoints that persist data do not save it. Endpoints that do not persist data leave no record of the request. The response includes the header `X-Corti-Retention-Policy: acknowledged` to confirm that the API applied the retention preference. If you omit the header or set it to any other value, the default retention policy applies and the API retains the data.
    /// </summary>
    [JsonIgnore]
    public CodesPredictRequestXCortiRetentionPolicy? CortiRetentionPolicy { get; set; }

    /// <summary>
    /// List of coding systems for prediction
    /// </summary>
    [JsonPropertyName("system")]
    public IEnumerable<CommonCodingSystemEnum> System { get; set; } =
        new List<CommonCodingSystemEnum>();

    /// <summary>
    /// Select either `text` or `documentId` as input context to the model for code prediction. Evidence indices in the response map to this array.
    /// </summary>
    [JsonPropertyName("context")]
    public IEnumerable<CommonAiContext> Context { get; set; } = new List<CommonAiContext>();

    /// <summary>
    /// Deprecated: use `filters` instead.
    /// </summary>
    [JsonPropertyName("filter")]
    public CodesFilter? Filter { get; set; }

    /// <summary>
    /// Optional list of system-scoped filters to restrict predicted codes, one per coding system.
    /// </summary>
    [JsonPropertyName("filters")]
    public IEnumerable<CodesSystemFilter>? Filters { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
