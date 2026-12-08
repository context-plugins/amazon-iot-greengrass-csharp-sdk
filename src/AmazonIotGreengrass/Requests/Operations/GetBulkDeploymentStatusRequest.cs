namespace AmazonIotGreengrass.Requests.Operations;

/// <summary>
/// The inputs of the GetBulkDeploymentStatus operation.
/// </summary>
public sealed record GetBulkDeploymentStatusRequest
{
    /// <summary>
    /// The ID of the bulk deployment.
    /// </summary>
    public required string BulkDeploymentId { get; init; }
}
