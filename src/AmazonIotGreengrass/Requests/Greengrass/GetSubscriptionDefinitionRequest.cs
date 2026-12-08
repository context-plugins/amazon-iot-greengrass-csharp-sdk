namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the GetSubscriptionDefinition operation.
/// </summary>
public sealed record GetSubscriptionDefinitionRequest
{
    /// <summary>
    /// The ID of the subscription definition.
    /// </summary>
    public required string SubscriptionDefinitionId { get; init; }
}
