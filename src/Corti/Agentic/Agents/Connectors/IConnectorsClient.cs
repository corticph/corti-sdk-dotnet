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
}
