using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the CreateDeployment operation.
/// </summary>
public sealed record CreateDeploymentRequest
{
    public GreengrassV2DeploymentsRequest? Body { get; init; }
}
