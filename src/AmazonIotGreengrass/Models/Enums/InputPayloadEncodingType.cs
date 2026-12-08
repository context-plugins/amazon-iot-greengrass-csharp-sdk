using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The encoding type that the Lambda function supports. Default: json
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InputPayloadEncodingType>))]
public sealed class InputPayloadEncodingType : OpenStringEnum<InputPayloadEncodingType>
{
    private InputPayloadEncodingType(string value) : base(value)
    {
    }

    public static readonly InputPayloadEncodingType Json = new("json");

    public static readonly InputPayloadEncodingType Binary = new("binary");

    public TResult Match<TResult>(Func<TResult> onJson, Func<TResult> onBinary, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Json => onJson(),
            _ when this == Binary => onBinary(),
            _ => otherwise(Value)
        };

    public void Match(Action onJson, Action onBinary, Action<string> otherwise)
    {
        if (this == Json) onJson();
        else if (this == Binary) onBinary();
        else otherwise(Value);
    }
}
