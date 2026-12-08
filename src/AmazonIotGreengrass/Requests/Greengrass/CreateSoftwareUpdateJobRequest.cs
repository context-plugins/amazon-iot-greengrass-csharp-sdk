using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the CreateSoftwareUpdateJob operation.
/// </summary>
public sealed record CreateSoftwareUpdateJobRequest
{
    /// <summary>
    /// A client token used to correlate requests and responses.
    /// </summary>
    public string? XAmznClientToken { get; init; }

    public GreengrassUpdatesRequest? Body { get; init; }
}
