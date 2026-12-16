using Corti;

namespace Corti.Agentic.Agents;

public partial interface IConnectorsClient
{
    WithRawResponseTask<AgenticConnectorsListResponse> ListAsync(
        string agentId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<CommonConnectorResponse> CreateAsync(
        string agentId,
        CommonConnectorCreateRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<CommonConnectorResponse> GetAsync(
        string agentId,
        string agentConnectorId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask DeleteAsync(
        string agentId,
        string agentConnectorId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Partially updates an agent-scoped connector using JSON Merge Patch
    /// (RFC 7386). `type` is immutable. The update is applied in place: the connector id is stable and the change takes effect on the next run.
    /// Each connector type accepts a different subset of the request fields; providing a field the type does not accept returns `400` `CONNECTOR_FIELD_NOT_PATCHABLE` with `field` and `type` details:
    /// | Field | mcp | a2a | schema | agent | registry (agent) |
    /// | -- | -- | -- | -- | -- | -- |
    /// | `enabled` | yes | yes | yes | yes | yes |
    /// | `name` | yes | yes | yes (re-validated) | no | no |
    /// | `url` | yes | yes | no | no | no |
    /// | `auth` | yes | no | no | no | no |
    /// | `config` | no | no | no | no | yes (resolved against the referenced
    /// version's `configSchema`) |
    /// Null semantics per field: `enabled: null` resets to the default
    /// `true`; `auth: null` (mcp) resets auth to `none`; `config: null`
    /// (registry agent) clears the resolved config; `name: null` and
    /// `url: null` return `400` `CONNECTOR_FIELD_NOT_CLEARABLE`.
    /// </summary>
    WithRawResponseTask<CommonConnectorResponse> UpdateAsync(
        string agentId,
        string agentConnectorId,
        AgenticConnectorsPatchRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
