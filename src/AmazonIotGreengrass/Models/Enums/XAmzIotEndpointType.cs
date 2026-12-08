using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzIotEndpointType>))]
public sealed class XAmzIotEndpointType : OpenStringEnum<XAmzIotEndpointType>
{
    private XAmzIotEndpointType(string value) : base(value)
    {
    }

    public static readonly XAmzIotEndpointType Fips = new("fips");

    public static readonly XAmzIotEndpointType Standard = new("standard");

    public TResult Match<TResult>(Func<TResult> onFips, Func<TResult> onStandard, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fips => onFips(),
            _ when this == Standard => onStandard(),
            _ => otherwise(Value)
        };

    public void Match(Action onFips, Action onStandard, Action<string> otherwise)
    {
        if (this == Fips) onFips();
        else if (this == Standard) onStandard();
        else otherwise(Value);
    }
}
