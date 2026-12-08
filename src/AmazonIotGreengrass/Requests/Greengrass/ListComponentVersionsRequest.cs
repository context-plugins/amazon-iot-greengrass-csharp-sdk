namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the ListComponentVersions operation.
/// </summary>
public sealed record ListComponentVersionsRequest
{
    /// <summary>
    /// The ARN of the component.
    /// </summary>
    public required string Arn { get; init; }

    /// <summary>
    /// The maximum number of results to be returned per paginated request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }
}
