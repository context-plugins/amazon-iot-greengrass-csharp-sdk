namespace AmazonIotGreengrass.Requests.Versions;

/// <summary>
/// The inputs of the GetCoreDefinitionVersion operation.
/// </summary>
public sealed record GetCoreDefinitionVersionRequest
{
    /// <summary>
    /// The ID of the core definition.
    /// </summary>
    public required string CoreDefinitionId { get; init; }

    /// <summary>
    /// The ID of the core definition version. This value maps to the ''Version'' property of the corresponding ''VersionInformation'' object, which is returned by ''ListCoreDefinitionVersions'' requests. If the version is the last one that was associated with a core definition, the value also maps to the ''LatestVersion'' property of the corresponding ''DefinitionInformation'' object.
    /// </summary>
    public required string CoreDefinitionVersionId { get; init; }
}
