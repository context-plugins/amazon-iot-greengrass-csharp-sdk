namespace AmazonIotGreengrass.Requests.Operations;

/// <summary>
/// The inputs of the GetDeploymentStatus operation.
/// </summary>
public sealed record GetDeploymentStatusRequest
{
    /// <summary>
    /// The ID of the deployment.
    /// </summary>
    public required string DeploymentId { get; init; }

    /// <summary>
    /// The ID of the Greengrass group.
    /// </summary>
    public required string GroupId { get; init; }
}
