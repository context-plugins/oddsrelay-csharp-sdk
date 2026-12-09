using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FeedType>))]
public sealed class FeedType : OpenStringEnum<FeedType>
{
    private FeedType(string value) : base(value)
    {
    }

    public static readonly FeedType HistoricalFiles = new("historical_files");

    public TResult Match<TResult>(Func<TResult> onHistoricalFiles, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HistoricalFiles => onHistoricalFiles(),
            _ => otherwise(Value)
        };

    public void Match(Action onHistoricalFiles, Action<string> otherwise)
    {
        if (this == HistoricalFiles) onHistoricalFiles();
        else otherwise(Value);
    }
}
