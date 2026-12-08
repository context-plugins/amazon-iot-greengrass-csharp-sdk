using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the CreateComponentVersion operation.
/// </summary>
public sealed record CreateComponentVersionRequest
{
    public GreengrassV2CreateComponentVersionRequest? Body { get; init; }
}
