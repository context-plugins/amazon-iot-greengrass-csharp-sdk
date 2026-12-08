using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The status of the deployment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeploymentStatus>))]
public sealed class DeploymentStatus : OpenStringEnum<DeploymentStatus>
{
    private DeploymentStatus(string value) : base(value)
    {
    }

    public static readonly DeploymentStatus Active = new("ACTIVE");

    public static readonly DeploymentStatus Completed = new("COMPLETED");

    public static readonly DeploymentStatus Canceled = new("CANCELED");

    public static readonly DeploymentStatus Failed = new("FAILED");

    public static readonly DeploymentStatus Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onCompleted,
        Func<TResult> onCanceled,
        Func<TResult> onFailed,
        Func<TResult> onInactive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Completed => onCompleted(),
            _ when this == Canceled => onCanceled(),
            _ when this == Failed => onFailed(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onCompleted,
        Action onCanceled,
        Action onFailed,
        Action onInactive,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Completed) onCompleted();
        else if (this == Canceled) onCanceled();
        else if (this == Failed) onFailed();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
