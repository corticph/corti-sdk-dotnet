using Corti;
using Corti.Core;
using global::System.Text.Json.Serialization;

namespace Corti.Agentic.Agents;

[Serializable]
public record AgenticConnectorsPatchRequest
{
    /// <summary>
    /// Whether the connector is active. `null` resets to the default `true`.
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>
    /// New connector name. `null` is rejected with `400` `CONNECTOR_FIELD_NOT_CLEARABLE`.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// New connector URL; `null` is rejected with `400` `CONNECTOR_FIELD_NOT_CLEARABLE`.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>
    /// New connector config for registry agent connectors, resolved against the referenced version's `configSchema`; `null` clears the resolved config. Other types return `400` `CONNECTOR_FIELD_NOT_PATCHABLE`.
    /// </summary>
    [JsonPropertyName("config")]
    public Dictionary<string, object?>? Config { get; set; }

    /// <summary>
    /// Replacement auth for `mcp` connectors; `null` resets auth to `none`.
    /// </summary>
    [JsonPropertyName("auth")]
    public CommonConnectorAuth? Auth { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
