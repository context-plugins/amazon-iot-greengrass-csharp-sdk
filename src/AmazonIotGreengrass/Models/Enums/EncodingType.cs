using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The expected encoding type of the input payload for the function. The default is ''json''.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncodingType>))]
public sealed class EncodingType : OpenStringEnum<EncodingType>
{
    private EncodingType(string value) : base(value)
    {
    }

    public static readonly EncodingType Binary = new("binary");

    public static readonly EncodingType Json = new("json");

    public TResult Match<TResult>(Func<TResult> onBinary, Func<TResult> onJson, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Binary => onBinary(),
            _ when this == Json => onJson(),
            _ => otherwise(Value)
        };

    public void Match(Action onBinary, Action onJson, Action<string> otherwise)
    {
        if (this == Binary) onBinary();
        else if (this == Json) onJson();
        else otherwise(Value);
    }
}
