using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Models;

public record EffectiveDeployment
{
    /// <summary>
    /// The ID of the deployment.
    /// </summary>
    [JsonPropertyName("deploymentId")]
    public required string DeploymentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the deployment.
    /// </summary>
    [JsonPropertyName("deploymentName")]
    public required string DeploymentName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the IoT job that applies the deployment to target devices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iotJobId")]
    public string? IotJobId { get; init; }

    /// <summary>
    /// The ARN of the IoT job that applies the deployment to target devices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iotJobArn")]
    public string? IotJobArn { get; init; }

    /// <summary>
    /// The description of the deployment job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ARN of the target IoT thing or thing group.
    /// </summary>
    [JsonPropertyName("targetArn")]
    public required string TargetArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the deployment job on the Greengrass core device. IN_PROGRESS – The deployment job is running. QUEUED – The deployment job is in the job queue and waiting to run. FAILED – The deployment failed. For more information, see the statusDetails field. COMPLETED – The deployment to an IoT thing was completed successfully. TIMED_OUT – The deployment didn't complete in the allotted time. CANCELED – The deployment was canceled by the user. REJECTED – The deployment was rejected. For more information, see the statusDetails field. SUCCEEDED – The deployment to an IoT thing group was complete
    /// </summary>
    [JsonPropertyName("coreDeviceExecutionStatus")]
    public required CoreDeviceExecutionStatus CoreDeviceExecutionStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason code for the update, if the job was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// The time at which the deployment was created, expressed in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("creationTimestamp")]
    public required DateTimeOffset CreationTimestamp { get; init; }

    /// <summary>
    /// The time at which the deployment job was last modified, expressed in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("modifiedTimestamp")]
    public required DateTimeOffset ModifiedTimestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusDetails")]
    public EffectiveDeploymentStatusDetails? StatusDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
