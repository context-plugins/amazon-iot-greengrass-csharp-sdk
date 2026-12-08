using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the ListCoreDevices operation.
/// </summary>
public sealed record ListCoreDevicesRequest
{
    /// <summary>
    /// The ARN of the IoT thing group by which to filter. If you specify this parameter, the list includes only core devices that have successfully deployed a deployment that targets the thing group. When you remove a core device from a thing group, the list continues to include that core device.
    /// </summary>
    public string? ThingGroupArn { get; init; }

    /// <summary>
    /// The core device status by which to filter. If you specify this parameter, the list includes only core devices that have this status. Choose one of the following options: HEALTHY – The IoT Greengrass Core software and all components run on the core device without issue. UNHEALTHY – The IoT Greengrass Core software or a component is in a failed state on the core device.
    /// </summary>
    public StatusListCoreDevices? Status { get; init; }

    /// <summary>
    /// The maximum number of results to be returned per paginated request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The runtime to be used by the core device. The runtime can be: aws_nucleus_classic aws_nucleus_lite
    /// </summary>
    public string? Runtime { get; init; }
}
