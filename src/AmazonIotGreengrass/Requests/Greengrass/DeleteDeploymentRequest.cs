namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the DeleteDeployment operation.
/// </summary>
public sealed record DeleteDeploymentRequest
{
    /// <summary>
    /// The ID of the deployment.
    /// </summary>
    public required string DeploymentId { get; init; }
}
