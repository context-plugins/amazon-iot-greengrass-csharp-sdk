namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the DeleteSubscriptionDefinition operation.
/// </summary>
public sealed record DeleteSubscriptionDefinitionRequest
{
    /// <summary>
    /// The ID of the subscription definition.
    /// </summary>
    public required string SubscriptionDefinitionId { get; init; }
}
