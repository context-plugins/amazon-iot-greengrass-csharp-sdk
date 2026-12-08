namespace AmazonIotGreengrass.Requests.Versions;

/// <summary>
/// The inputs of the GetResourceDefinitionVersion operation.
/// </summary>
public sealed record GetResourceDefinitionVersionRequest
{
    /// <summary>
    /// The ID of the resource definition.
    /// </summary>
    public required string ResourceDefinitionId { get; init; }

    /// <summary>
    /// The ID of the resource definition version. This value maps to the ''Version'' property of the corresponding ''VersionInformation'' object, which is returned by ''ListResourceDefinitionVersions'' requests. If the version is the last one that was associated with a resource definition, the value also maps to the ''LatestVersion'' property of the corresponding ''DefinitionInformation'' object.
    /// </summary>
    public required string ResourceDefinitionVersionId { get; init; }
}
