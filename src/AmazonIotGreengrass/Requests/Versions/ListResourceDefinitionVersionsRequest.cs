namespace AmazonIotGreengrass.Requests.Versions;

/// <summary>
/// The inputs of the ListResourceDefinitionVersions operation.
/// </summary>
public sealed record ListResourceDefinitionVersionsRequest
{
    /// <summary>
    /// The ID of the resource definition.
    /// </summary>
    public required string ResourceDefinitionId { get; init; }

    /// <summary>
    /// The maximum number of results to be returned per request.
    /// </summary>
    public string? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results, or ''null'' if there are no additional results.
    /// </summary>
    public string? NextToken { get; init; }
}
