namespace AmazonIotGreengrass.Requests.Versions;

/// <summary>
/// The inputs of the GetConnectorDefinitionVersion operation.
/// </summary>
public sealed record GetConnectorDefinitionVersionRequest
{
    /// <summary>
    /// The ID of the connector definition.
    /// </summary>
    public required string ConnectorDefinitionId { get; init; }

    /// <summary>
    /// The ID of the connector definition version. This value maps to the ''Version'' property of the corresponding ''VersionInformation'' object, which is returned by ''ListConnectorDefinitionVersions'' requests. If the version is the last one that was associated with a connector definition, the value also maps to the ''LatestVersion'' property of the corresponding ''DefinitionInformation'' object.
    /// </summary>
    public required string ConnectorDefinitionVersionId { get; init; }

    /// <summary>
    /// The token for the next set of results, or ''null'' if there are no additional results.
    /// </summary>
    public string? NextToken { get; init; }
}
