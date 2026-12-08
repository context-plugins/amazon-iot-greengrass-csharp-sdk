using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record FunctionConfigurationEnvironment
{
    /// <summary>
    /// If true, the Lambda function is allowed to access the host's /sys folder. Use this when the Lambda function needs to read device information from /sys. This setting applies only when you run the Lambda function in a Greengrass container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessSysfs")]
    public bool? AccessSysfs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Execution")]
    public FunctionExecutionConfig? Execution { get; init; }

    /// <summary>
    /// A list of the resources, with their permissions, to which the Lambda function will be granted access. A Lambda function can have at most 10 resources. ResourceAccessPolicies apply only when you run the Lambda function in a Greengrass container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceAccessPolicies")]
    public IReadOnlyList<ResourceAccessPolicy>? ResourceAccessPolicies { get; init; }

    /// <summary>
    /// Environment variables for the Lambda function's configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Variables")]
    public IReadOnlyDictionary<string, string>? Variables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FunctionConfigurationEnvironment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccessSysfs.ValueEquals(other.AccessSysfs)
            && Execution.ValueEquals(other.Execution)
            && ResourceAccessPolicies.ValueEquals(other.ResourceAccessPolicies)
            && Variables.ValueEquals(other.Variables)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccessSysfs);
        hash.AddValue(Execution);
        hash.AddValue(ResourceAccessPolicies);
        hash.AddValue(Variables);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
