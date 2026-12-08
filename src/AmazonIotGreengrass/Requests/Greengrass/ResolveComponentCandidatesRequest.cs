using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the ResolveComponentCandidates operation.
/// </summary>
public sealed record ResolveComponentCandidatesRequest
{
    public GreengrassV2ResolveComponentCandidatesRequest? Body { get; init; }
}
