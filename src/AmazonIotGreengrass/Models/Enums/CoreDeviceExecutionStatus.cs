using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The status of the deployment job on the Greengrass core device. IN_PROGRESS – The deployment job is running. QUEUED – The deployment job is in the job queue and waiting to run. FAILED – The deployment failed. For more information, see the statusDetails field. COMPLETED – The deployment to an IoT thing was completed successfully. TIMED_OUT – The deployment didn't complete in the allotted time. CANCELED – The deployment was canceled by the user. REJECTED – The deployment was rejected. For more information, see the statusDetails field. SUCCEEDED – The deployment to an IoT thing group was complete
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CoreDeviceExecutionStatus>))]
public sealed class CoreDeviceExecutionStatus : OpenStringEnum<CoreDeviceExecutionStatus>
{
    private CoreDeviceExecutionStatus(string value) : base(value)
    {
    }

    public static readonly CoreDeviceExecutionStatus InProgress = new("IN_PROGRESS");

    public static readonly CoreDeviceExecutionStatus Queued = new("QUEUED");

    public static readonly CoreDeviceExecutionStatus Failed = new("FAILED");

    public static readonly CoreDeviceExecutionStatus Completed = new("COMPLETED");

    public static readonly CoreDeviceExecutionStatus TimedOut = new("TIMED_OUT");

    public static readonly CoreDeviceExecutionStatus Canceled = new("CANCELED");

    public static readonly CoreDeviceExecutionStatus Rejected = new("REJECTED");

    public static readonly CoreDeviceExecutionStatus Succeeded = new("SUCCEEDED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onQueued,
        Func<TResult> onFailed,
        Func<TResult> onCompleted,
        Func<TResult> onTimedOut,
        Func<TResult> onCanceled,
        Func<TResult> onRejected,
        Func<TResult> onSucceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Queued => onQueued(),
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ when this == TimedOut => onTimedOut(),
            _ when this == Canceled => onCanceled(),
            _ when this == Rejected => onRejected(),
            _ when this == Succeeded => onSucceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onQueued,
        Action onFailed,
        Action onCompleted,
        Action onTimedOut,
        Action onCanceled,
        Action onRejected,
        Action onSucceeded,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Queued) onQueued();
        else if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else if (this == TimedOut) onTimedOut();
        else if (this == Canceled) onCanceled();
        else if (this == Rejected) onRejected();
        else if (this == Succeeded) onSucceeded();
        else otherwise(Value);
    }
}
