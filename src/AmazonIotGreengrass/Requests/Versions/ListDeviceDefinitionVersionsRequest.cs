namespace AmazonIotGreengrass.Requests.Versions;

/// <summary>
/// The inputs of the ListDeviceDefinitionVersions operation.
/// </summary>
public sealed record ListDeviceDefinitionVersionsRequest
{
    /// <summary>
    /// The ID of the device definition.
    /// </summary>
    public required string DeviceDefinitionId { get; init; }

    /// <summary>
    /// The maximum number of results to be returned per request.
    /// </summary>
    public string? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results, or ''null'' if there are no additional results.
    /// </summary>
    public string? NextToken { get; init; }
}
