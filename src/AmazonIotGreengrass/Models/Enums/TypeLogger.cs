using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The type of log output which will be used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeLogger>))]
public sealed class TypeLogger : OpenStringEnum<TypeLogger>
{
    private TypeLogger(string value) : base(value)
    {
    }

    public static readonly TypeLogger FileSystem = new("FileSystem");

    public static readonly TypeLogger AwsCloudWatch = new("AWSCloudWatch");

    public TResult Match<TResult>(Func<TResult> onFileSystem,
        Func<TResult> onAwsCloudWatch,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FileSystem => onFileSystem(),
            _ when this == AwsCloudWatch => onAwsCloudWatch(),
            _ => otherwise(Value)
        };

    public void Match(Action onFileSystem, Action onAwsCloudWatch, Action<string> otherwise)
    {
        if (this == FileSystem) onFileSystem();
        else if (this == AwsCloudWatch) onAwsCloudWatch();
        else otherwise(Value);
    }
}
