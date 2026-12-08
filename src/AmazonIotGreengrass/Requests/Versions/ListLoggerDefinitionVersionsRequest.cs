namespace AmazonIotGreengrass.Requests.Versions;

/// <summary>
/// The inputs of the ListLoggerDefinitionVersions operation.
/// </summary>
public sealed record ListLoggerDefinitionVersionsRequest
{
    /// <summary>
    /// The ID of the logger definition.
    /// </summary>
    public required string LoggerDefinitionId { get; init; }

    /// <summary>
    /// The maximum number of results to be returned per request.
    /// </summary>
    public string? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results, or ''null'' if there are no additional results.
    /// </summary>
    public string? NextToken { get; init; }
}
