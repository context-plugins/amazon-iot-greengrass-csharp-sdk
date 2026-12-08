namespace AmazonIotGreengrass.Requests.Operations;

/// <summary>
/// The inputs of the ListBulkDeploymentDetailedReports operation.
/// </summary>
public sealed record ListBulkDeploymentDetailedReportsRequest
{
    /// <summary>
    /// The ID of the bulk deployment.
    /// </summary>
    public required string BulkDeploymentId { get; init; }

    /// <summary>
    /// The maximum number of results to be returned per request.
    /// </summary>
    public string? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results, or ''null'' if there are no additional results.
    /// </summary>
    public string? NextToken { get; init; }
}
