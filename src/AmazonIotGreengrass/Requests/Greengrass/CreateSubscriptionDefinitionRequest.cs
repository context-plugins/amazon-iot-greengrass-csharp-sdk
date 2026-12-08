using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the CreateSubscriptionDefinition operation.
/// </summary>
public sealed record CreateSubscriptionDefinitionRequest
{
    /// <summary>
    /// A client token used to correlate requests and responses.
    /// </summary>
    public string? XAmznClientToken { get; init; }

    public GreengrassDefinitionSubscriptionsRequest? Body { get; init; }
}
