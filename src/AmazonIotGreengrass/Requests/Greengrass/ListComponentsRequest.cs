using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the ListComponents operation.
/// </summary>
public sealed record ListComponentsRequest
{
    /// <summary>
    /// The scope of the components to list. Default: PRIVATE
    /// </summary>
    public Scope? Scope { get; init; }

    /// <summary>
    /// The maximum number of results to be returned per paginated request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }
}
