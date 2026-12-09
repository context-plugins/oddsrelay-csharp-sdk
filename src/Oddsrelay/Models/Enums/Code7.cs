using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// Stable machine code; branch on this, never on <c>message</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code7>))]
public sealed class Code7 : OpenStringEnum<Code7>
{
    private Code7(string value) : base(value)
    {
    }

    public static readonly Code7 BadRequest = new("bad_request");

    public static readonly Code7 MissingParam = new("missing_param");

    public static readonly Code7 RegionRequired = new("region_required");

    public static readonly Code7 UnknownSport = new("unknown_sport");

    public static readonly Code7 UnknownMarket = new("unknown_market");

    public static readonly Code7 UnknownBookmaker = new("unknown_bookmaker");

    public static readonly Code7 UnknownExchange = new("unknown_exchange");

    public static readonly Code7 SportNotServedByThisWorker = new("sport_not_served_by_this_worker");

    public static readonly Code7 DateOutOfRange = new("date_out_of_range");

    public TResult Match<TResult>(Func<TResult> onBadRequest,
        Func<TResult> onMissingParam,
        Func<TResult> onRegionRequired,
        Func<TResult> onUnknownSport,
        Func<TResult> onUnknownMarket,
        Func<TResult> onUnknownBookmaker,
        Func<TResult> onUnknownExchange,
        Func<TResult> onSportNotServedByThisWorker,
        Func<TResult> onDateOutOfRange,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BadRequest => onBadRequest(),
            _ when this == MissingParam => onMissingParam(),
            _ when this == RegionRequired => onRegionRequired(),
            _ when this == UnknownSport => onUnknownSport(),
            _ when this == UnknownMarket => onUnknownMarket(),
            _ when this == UnknownBookmaker => onUnknownBookmaker(),
            _ when this == UnknownExchange => onUnknownExchange(),
            _ when this == SportNotServedByThisWorker => onSportNotServedByThisWorker(),
            _ when this == DateOutOfRange => onDateOutOfRange(),
            _ => otherwise(Value)
        };

    public void Match(Action onBadRequest,
        Action onMissingParam,
        Action onRegionRequired,
        Action onUnknownSport,
        Action onUnknownMarket,
        Action onUnknownBookmaker,
        Action onUnknownExchange,
        Action onSportNotServedByThisWorker,
        Action onDateOutOfRange,
        Action<string> otherwise)
    {
        if (this == BadRequest) onBadRequest();
        else if (this == MissingParam) onMissingParam();
        else if (this == RegionRequired) onRegionRequired();
        else if (this == UnknownSport) onUnknownSport();
        else if (this == UnknownMarket) onUnknownMarket();
        else if (this == UnknownBookmaker) onUnknownBookmaker();
        else if (this == UnknownExchange) onUnknownExchange();
        else if (this == SportNotServedByThisWorker) onSportNotServedByThisWorker();
        else if (this == DateOutOfRange) onDateOutOfRange();
        else otherwise(Value);
    }
}
