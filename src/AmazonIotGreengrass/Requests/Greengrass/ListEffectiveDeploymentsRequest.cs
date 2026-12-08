namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the ListEffectiveDeployments operation.
/// </summary>
public sealed record ListEffectiveDeploymentsRequest
{
    /// <summary>
    /// The name of the core device. This is also the name of the IoT thing.
    /// </summary>
    public required string CoreDeviceThingName { get; init; }

    /// <summary>
    /// The maximum number of results to be returned per paginated request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }
}
