namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the CancelDeployment operation.
/// </summary>
public sealed record CancelDeploymentRequest
{
    /// <summary>
    /// The ID of the deployment.
    /// </summary>
    public required string DeploymentId { get; init; }
}
