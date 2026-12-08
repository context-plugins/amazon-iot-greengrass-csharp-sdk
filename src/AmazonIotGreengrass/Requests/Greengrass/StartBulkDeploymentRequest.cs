using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the StartBulkDeployment operation.
/// </summary>
public sealed record StartBulkDeploymentRequest
{
    /// <summary>
    /// A client token used to correlate requests and responses.
    /// </summary>
    public string? XAmznClientToken { get; init; }

    public GreengrassBulkDeploymentsRequest? Body { get; init; }
}
