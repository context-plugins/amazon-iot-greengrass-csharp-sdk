using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// Whether or not to notify components and wait for components to become safe to update. Choose from the following options: NOTIFY_COMPONENTS – The deployment notifies each component before it stops and updates that component. Components can use the SubscribeToComponentUpdates IPC operation to receive these notifications. Then, components can respond with the DeferComponentUpdate IPC operation. For more information, see Create deployments in the IoT Greengrass V2 Developer Guide. SKIP_NOTIFY_COMPONENTS – The deployment doesn't notify components or wait for them to be safe to update. Default: NOTI
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionEnum>))]
public sealed class ActionEnum : OpenStringEnum<ActionEnum>
{
    private ActionEnum(string value) : base(value)
    {
    }

    public static readonly ActionEnum NotifyComponents = new("NOTIFY_COMPONENTS");

    public static readonly ActionEnum SkipNotifyComponents = new("SKIP_NOTIFY_COMPONENTS");

    public TResult Match<TResult>(Func<TResult> onNotifyComponents,
        Func<TResult> onSkipNotifyComponents,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotifyComponents => onNotifyComponents(),
            _ when this == SkipNotifyComponents => onSkipNotifyComponents(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotifyComponents, Action onSkipNotifyComponents, Action<string> otherwise)
    {
        if (this == NotifyComponents) onNotifyComponents();
        else if (this == SkipNotifyComponents) onSkipNotifyComponents();
        else otherwise(Value);
    }
}
