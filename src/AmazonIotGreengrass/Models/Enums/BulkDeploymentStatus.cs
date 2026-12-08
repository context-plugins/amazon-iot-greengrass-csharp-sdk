using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The status of the bulk deployment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BulkDeploymentStatus>))]
public sealed class BulkDeploymentStatus : OpenStringEnum<BulkDeploymentStatus>
{
    private BulkDeploymentStatus(string value) : base(value)
    {
    }

    public static readonly BulkDeploymentStatus Initializing = new("Initializing");

    public static readonly BulkDeploymentStatus Running = new("Running");

    public static readonly BulkDeploymentStatus Completed = new("Completed");

    public static readonly BulkDeploymentStatus Stopping = new("Stopping");

    public static readonly BulkDeploymentStatus Stopped = new("Stopped");

    public static readonly BulkDeploymentStatus Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onInitializing,
        Func<TResult> onRunning,
        Func<TResult> onCompleted,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initializing => onInitializing(),
            _ when this == Running => onRunning(),
            _ when this == Completed => onCompleted(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitializing,
        Action onRunning,
        Action onCompleted,
        Action onStopping,
        Action onStopped,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Initializing) onInitializing();
        else if (this == Running) onRunning();
        else if (this == Completed) onCompleted();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
