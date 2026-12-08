namespace AmazonIotGreengrass.Requests.Versions;

/// <summary>
/// The inputs of the GetSubscriptionDefinitionVersion operation.
/// </summary>
public sealed record GetSubscriptionDefinitionVersionRequest
{
    /// <summary>
    /// The ID of the subscription definition.
    /// </summary>
    public required string SubscriptionDefinitionId { get; init; }

    /// <summary>
    /// The ID of the subscription definition version. This value maps to the ''Version'' property of the corresponding ''VersionInformation'' object, which is returned by ''ListSubscriptionDefinitionVersions'' requests. If the version is the last one that was associated with a subscription definition, the value also maps to the ''LatestVersion'' property of the corresponding ''DefinitionInformation'' object.
    /// </summary>
    public required string SubscriptionDefinitionVersionId { get; init; }

    /// <summary>
    /// The token for the next set of results, or ''null'' if there are no additional results.
    /// </summary>
    public string? NextToken { get; init; }
}
