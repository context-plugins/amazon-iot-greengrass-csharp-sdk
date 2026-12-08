namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the GetDeployment operation.
/// </summary>
public sealed record GetDeploymentRequest
{
    /// <summary>
    /// The ID of the deployment.
    /// </summary>
    public required string DeploymentId { get; init; }
}
