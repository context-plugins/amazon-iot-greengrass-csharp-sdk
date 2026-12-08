using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the ListDeployments operation.
/// </summary>
public sealed record ListDeploymentsRequest
{
    /// <summary>
    /// The ARN of the target IoT thing or thing group.
    /// </summary>
    public string? TargetArn { get; init; }

    /// <summary>
    /// The filter for the list of deployments. Choose one of the following options: ALL – The list includes all deployments. LATEST_ONLY – The list includes only the latest revision of each deployment. Default: LATEST_ONLY
    /// </summary>
    public HistoryFilter? HistoryFilter { get; init; }

    /// <summary>
    /// The parent deployment's target ARN within a subdeployment.
    /// </summary>
    public string? ParentTargetArn { get; init; }

    /// <summary>
    /// The maximum number of results to be returned per paginated request. Default: 50
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }
}
