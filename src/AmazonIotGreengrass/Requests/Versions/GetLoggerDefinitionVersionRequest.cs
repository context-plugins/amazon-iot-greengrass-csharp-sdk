namespace AmazonIotGreengrass.Requests.Versions;

/// <summary>
/// The inputs of the GetLoggerDefinitionVersion operation.
/// </summary>
public sealed record GetLoggerDefinitionVersionRequest
{
    /// <summary>
    /// The ID of the logger definition.
    /// </summary>
    public required string LoggerDefinitionId { get; init; }

    /// <summary>
    /// The ID of the logger definition version. This value maps to the ''Version'' property of the corresponding ''VersionInformation'' object, which is returned by ''ListLoggerDefinitionVersions'' requests. If the version is the last one that was associated with a logger definition, the value also maps to the ''LatestVersion'' property of the corresponding ''DefinitionInformation'' object.
    /// </summary>
    public required string LoggerDefinitionVersionId { get; init; }

    /// <summary>
    /// The token for the next set of results, or ''null'' if there are no additional results.
    /// </summary>
    public string? NextToken { get; init; }
}
