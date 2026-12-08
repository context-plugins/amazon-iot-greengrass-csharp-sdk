using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoftwareToUpdate>))]
public sealed class SoftwareToUpdate : OpenStringEnum<SoftwareToUpdate>
{
    private SoftwareToUpdate(string value) : base(value)
    {
    }

    public static readonly SoftwareToUpdate Core = new("core");

    public static readonly SoftwareToUpdate OtaAgent = new("ota_agent");

    public TResult Match<TResult>(Func<TResult> onCore, Func<TResult> onOtaAgent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Core => onCore(),
            _ when this == OtaAgent => onOtaAgent(),
            _ => otherwise(Value)
        };

    public void Match(Action onCore, Action onOtaAgent, Action<string> otherwise)
    {
        if (this == Core) onCore();
        else if (this == OtaAgent) onOtaAgent();
        else otherwise(Value);
    }
}
