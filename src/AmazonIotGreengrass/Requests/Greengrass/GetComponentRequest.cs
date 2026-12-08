using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the GetComponent operation.
/// </summary>
public sealed record GetComponentRequest
{
    /// <summary>
    /// The ARN of the component version.
    /// </summary>
    public required string Arn { get; init; }

    /// <summary>
    /// The format of the recipe.
    /// </summary>
    public RecipeOutputFormatGetComponent? RecipeOutputFormat { get; init; }
}
