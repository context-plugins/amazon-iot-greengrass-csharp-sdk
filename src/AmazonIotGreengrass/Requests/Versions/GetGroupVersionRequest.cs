namespace AmazonIotGreengrass.Requests.Versions;

/// <summary>
/// The inputs of the GetGroupVersion operation.
/// </summary>
public sealed record GetGroupVersionRequest
{
    /// <summary>
    /// The ID of the Greengrass group.
    /// </summary>
    public required string GroupId { get; init; }

    /// <summary>
    /// The ID of the group version. This value maps to the ''Version'' property of the corresponding ''VersionInformation'' object, which is returned by ''ListGroupVersions'' requests. If the version is the last one that was associated with a group, the value also maps to the ''LatestVersion'' property of the corresponding ''GroupInformation'' object.
    /// </summary>
    public required string GroupVersionId { get; init; }
}
