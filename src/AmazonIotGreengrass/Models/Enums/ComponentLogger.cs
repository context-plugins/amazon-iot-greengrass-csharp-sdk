using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The component that will be subject to logging.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComponentLogger>))]
public sealed class ComponentLogger : OpenStringEnum<ComponentLogger>
{
    private ComponentLogger(string value) : base(value)
    {
    }

    public static readonly ComponentLogger GreengrassSystem = new("GreengrassSystem");

    public static readonly ComponentLogger Lambda = new("Lambda");

    public TResult Match<TResult>(Func<TResult> onGreengrassSystem,
        Func<TResult> onLambda,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GreengrassSystem => onGreengrassSystem(),
            _ when this == Lambda => onLambda(),
            _ => otherwise(Value)
        };

    public void Match(Action onGreengrassSystem, Action onLambda, Action<string> otherwise)
    {
        if (this == GreengrassSystem) onGreengrassSystem();
        else if (this == Lambda) onLambda();
        else otherwise(Value);
    }
}
