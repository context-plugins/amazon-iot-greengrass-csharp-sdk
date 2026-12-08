using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record ComponentDeploymentSpecification
{
    /// <summary>
    /// The version of the component.
    /// </summary>
    [JsonPropertyName("componentVersion")]
    public required string ComponentVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationUpdate")]
    public ComponentConfigurationUpdate? ConfigurationUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runWith")]
    public ComponentRunWith? RunWith { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
