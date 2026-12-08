using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TopologyFilter>))]
public sealed class TopologyFilter : OpenStringEnum<TopologyFilter>
{
    private TopologyFilter(string value) : base(value)
    {
    }

    public static readonly TopologyFilter All = new("ALL");

    public static readonly TopologyFilter Root = new("ROOT");

    public TResult Match<TResult>(Func<TResult> onAll, Func<TResult> onRoot, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Root => onRoot(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onRoot, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Root) onRoot();
        else otherwise(Value);
    }
}
