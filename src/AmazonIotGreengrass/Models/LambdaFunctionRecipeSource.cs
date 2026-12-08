using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record LambdaFunctionRecipeSource
{
    /// <summary>
    /// The ARN of the Lambda function. The ARN must include the version of the function to import. You can't use version aliases like $LATEST.
    /// </summary>
    [JsonPropertyName("lambdaArn")]
    public required string LambdaArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the component. Defaults to the name of the Lambda function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("componentName")]
    public string? ComponentName { get; init; }

    /// <summary>
    /// The version of the component. Defaults to the version of the Lambda function as a semantic version. For example, if your function version is 3, the component version becomes 3.0.0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("componentVersion")]
    public string? ComponentVersion { get; init; }

    /// <summary>
    /// The platforms that the component version supports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("componentPlatforms")]
    public IReadOnlyList<ComponentPlatform>? ComponentPlatforms { get; init; }

    /// <summary>
    /// The component versions on which this Lambda function component depends.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("componentDependencies")]
    public IReadOnlyDictionary<string, ComponentDependencyRequirement>? ComponentDependencies
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("componentLambdaParameters")]
    public LambdaExecutionParameters? ComponentLambdaParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LambdaFunctionRecipeSource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LambdaArn.ValueEquals(other.LambdaArn)
            && ComponentName.ValueEquals(other.ComponentName)
            && ComponentVersion.ValueEquals(other.ComponentVersion)
            && ComponentPlatforms.ValueEquals(other.ComponentPlatforms)
            && ComponentDependencies.ValueEquals(other.ComponentDependencies)
            && ComponentLambdaParameters.ValueEquals(other.ComponentLambdaParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LambdaArn);
        hash.AddValue(ComponentName);
        hash.AddValue(ComponentVersion);
        hash.AddValue(ComponentPlatforms);
        hash.AddValue(ComponentDependencies);
        hash.AddValue(ComponentLambdaParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
