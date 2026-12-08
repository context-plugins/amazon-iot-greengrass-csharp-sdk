using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<HistoryFilter>))]
public sealed class HistoryFilter : OpenStringEnum<HistoryFilter>
{
    private HistoryFilter(string value) : base(value)
    {
    }

    public static readonly HistoryFilter All = new("ALL");

    public static readonly HistoryFilter LatestOnly = new("LATEST_ONLY");

    public TResult Match<TResult>(Func<TResult> onAll, Func<TResult> onLatestOnly, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == LatestOnly => onLatestOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onLatestOnly, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == LatestOnly) onLatestOnly();
        else otherwise(Value);
    }
}
