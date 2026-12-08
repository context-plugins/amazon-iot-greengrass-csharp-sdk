using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the ListInstalledComponents operation.
/// </summary>
public sealed record ListInstalledComponentsRequest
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

    /// <summary>
    /// The filter for the list of components. Choose from the following options: ALL – The list includes all components installed on the core device. ROOT – The list includes only root components, which are components that you specify in a deployment. When you choose this option, the list doesn't include components that the core device installs as dependencies of other components. Default: ROOT
    /// </summary>
    public TopologyFilter? TopologyFilter { get; init; }
}
