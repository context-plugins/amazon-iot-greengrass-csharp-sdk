namespace AmazonIotGreengrass.Requests.Versions;

/// <summary>
/// The inputs of the GetDeviceDefinitionVersion operation.
/// </summary>
public sealed record GetDeviceDefinitionVersionRequest
{
    /// <summary>
    /// The ID of the device definition.
    /// </summary>
    public required string DeviceDefinitionId { get; init; }

    /// <summary>
    /// The ID of the device definition version. This value maps to the ''Version'' property of the corresponding ''VersionInformation'' object, which is returned by ''ListDeviceDefinitionVersions'' requests. If the version is the last one that was associated with a device definition, the value also maps to the ''LatestVersion'' property of the corresponding ''DefinitionInformation'' object.
    /// </summary>
    public required string DeviceDefinitionVersionId { get; init; }

    /// <summary>
    /// The token for the next set of results, or ''null'' if there are no additional results.
    /// </summary>
    public string? NextToken { get; init; }
}
