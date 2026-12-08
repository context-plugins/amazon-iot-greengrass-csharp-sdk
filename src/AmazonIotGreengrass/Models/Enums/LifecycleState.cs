using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The lifecycle state of the component.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LifecycleState>))]
public sealed class LifecycleState : OpenStringEnum<LifecycleState>
{
    private LifecycleState(string value) : base(value)
    {
    }

    public static readonly LifecycleState New = new("NEW");

    public static readonly LifecycleState Installed = new("INSTALLED");

    public static readonly LifecycleState Starting = new("STARTING");

    public static readonly LifecycleState Running = new("RUNNING");

    public static readonly LifecycleState Stopping = new("STOPPING");

    public static readonly LifecycleState Errored = new("ERRORED");

    public static readonly LifecycleState Broken = new("BROKEN");

    public static readonly LifecycleState Finished = new("FINISHED");

    public TResult Match<TResult>(Func<TResult> onNew,
        Func<TResult> onInstalled,
        Func<TResult> onStarting,
        Func<TResult> onRunning,
        Func<TResult> onStopping,
        Func<TResult> onErrored,
        Func<TResult> onBroken,
        Func<TResult> onFinished,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == New => onNew(),
            _ when this == Installed => onInstalled(),
            _ when this == Starting => onStarting(),
            _ when this == Running => onRunning(),
            _ when this == Stopping => onStopping(),
            _ when this == Errored => onErrored(),
            _ when this == Broken => onBroken(),
            _ when this == Finished => onFinished(),
            _ => otherwise(Value)
        };

    public void Match(Action onNew,
        Action onInstalled,
        Action onStarting,
        Action onRunning,
        Action onStopping,
        Action onErrored,
        Action onBroken,
        Action onFinished,
        Action<string> otherwise)
    {
        if (this == New) onNew();
        else if (this == Installed) onInstalled();
        else if (this == Starting) onStarting();
        else if (this == Running) onRunning();
        else if (this == Stopping) onStopping();
        else if (this == Errored) onErrored();
        else if (this == Broken) onBroken();
        else if (this == Finished) onFinished();
        else otherwise(Value);
    }
}
