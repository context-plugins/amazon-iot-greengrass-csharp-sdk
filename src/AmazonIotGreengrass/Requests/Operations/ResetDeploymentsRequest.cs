using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Operations;

/// <summary>
/// The inputs of the ResetDeployments operation.
/// </summary>
public sealed record ResetDeploymentsRequest
{
    /// <summary>
    /// The ID of the Greengrass group.
    /// </summary>
    public required string GroupId { get; init; }

    /// <summary>
    /// A client token used to correlate requests and responses.
    /// </summary>
    public string? XAmznClientToken { get; init; }

    public GreengrassGroupsDeploymentsResetRequest? Body { get; init; }
}
