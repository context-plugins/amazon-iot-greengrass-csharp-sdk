using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the UpdateSubscriptionDefinition operation.
/// </summary>
public sealed record UpdateSubscriptionDefinitionRequest
{
    /// <summary>
    /// The ID of the subscription definition.
    /// </summary>
    public required string SubscriptionDefinitionId { get; init; }

    public GreengrassDefinitionSubscriptionsRequestUpdateSubscriptionDefinition? Body { get; init; }
}
