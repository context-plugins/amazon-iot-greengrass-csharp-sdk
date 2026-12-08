using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The type of event source. Choose from the following options: PUB_SUB – Subscribe to local publish/subscribe messages. This event source type doesn't support MQTT wildcards (+ and #) in the event source topic. IOT_CORE – Subscribe to Amazon Web Services IoT Core MQTT messages. This event source type supports MQTT wildcards (+ and #) in the event source topic.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum PubSub = new("PUB_SUB");

    public static readonly TypeEnum IotCore = new("IOT_CORE");

    public TResult Match<TResult>(Func<TResult> onPubSub, Func<TResult> onIotCore, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PubSub => onPubSub(),
            _ when this == IotCore => onIotCore(),
            _ => otherwise(Value)
        };

    public void Match(Action onPubSub, Action onIotCore, Action<string> otherwise)
    {
        if (this == PubSub) onPubSub();
        else if (this == IotCore) onIotCore();
        else otherwise(Value);
    }
}
