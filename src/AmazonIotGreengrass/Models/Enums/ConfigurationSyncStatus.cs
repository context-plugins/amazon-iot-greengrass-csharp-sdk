using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// Synchronization status of the device reported configuration with the desired configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfigurationSyncStatus>))]
public sealed class ConfigurationSyncStatus : OpenStringEnum<ConfigurationSyncStatus>
{
    private ConfigurationSyncStatus(string value) : base(value)
    {
    }

    public static readonly ConfigurationSyncStatus InSync = new("InSync");

    public static readonly ConfigurationSyncStatus OutOfSync = new("OutOfSync");

    public TResult Match<TResult>(Func<TResult> onInSync, Func<TResult> onOutOfSync, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InSync => onInSync(),
            _ when this == OutOfSync => onOutOfSync(),
            _ => otherwise(Value)
        };

    public void Match(Action onInSync, Action onOutOfSync, Action<string> otherwise)
    {
        if (this == InSync) onInSync();
        else if (this == OutOfSync) onOutOfSync();
        else otherwise(Value);
    }
}
