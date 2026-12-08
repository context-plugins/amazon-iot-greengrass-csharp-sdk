namespace AmazonIotGreengrass.Requests.Operations;

/// <summary>
/// The inputs of the StopBulkDeployment operation.
/// </summary>
public sealed record StopBulkDeploymentRequest
{
    /// <summary>
    /// The ID of the bulk deployment.
    /// </summary>
    public required string BulkDeploymentId { get; init; }
}
