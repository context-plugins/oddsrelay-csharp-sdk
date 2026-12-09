using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// Stable machine code; branch on this, never on <c>message</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code6>))]
public sealed class Code6 : OpenStringEnum<Code6>
{
    private Code6(string value) : base(value)
    {
    }

    public static readonly Code6 AccountSuspended = new("account_suspended");

    public static readonly Code6 NotInKeyScope = new("not_in_key_scope");

    public static readonly Code6 ProductNotInRegion = new("product_not_in_region");

    public static readonly Code6 OriginNotAllowed = new("origin_not_allowed");

    public static readonly Code6 RegionNotInScope = new("region_not_in_scope");

    public static readonly Code6 BookmakerNotInRegion = new("bookmaker_not_in_region");

    public static readonly Code6 BookmakerNotInPlan = new("bookmaker_not_in_plan");

    public static readonly Code6 SportNotInPlan = new("sport_not_in_plan");

    public static readonly Code6 MarketNotInPlan = new("market_not_in_plan");

    public static readonly Code6 ExchangeNotInPlan = new("exchange_not_in_plan");

    public static readonly Code6 SchemaNotInScope = new("schema_not_in_scope");

    public static readonly Code6 ExchangeHistoryUnavailable = new("exchange_history_unavailable");

    public static readonly Code6 FilesNeedWholeScope = new("files_need_whole_scope");

    public TResult Match<TResult>(Func<TResult> onAccountSuspended,
        Func<TResult> onNotInKeyScope,
        Func<TResult> onProductNotInRegion,
        Func<TResult> onOriginNotAllowed,
        Func<TResult> onRegionNotInScope,
        Func<TResult> onBookmakerNotInRegion,
        Func<TResult> onBookmakerNotInPlan,
        Func<TResult> onSportNotInPlan,
        Func<TResult> onMarketNotInPlan,
        Func<TResult> onExchangeNotInPlan,
        Func<TResult> onSchemaNotInScope,
        Func<TResult> onExchangeHistoryUnavailable,
        Func<TResult> onFilesNeedWholeScope,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountSuspended => onAccountSuspended(),
            _ when this == NotInKeyScope => onNotInKeyScope(),
            _ when this == ProductNotInRegion => onProductNotInRegion(),
            _ when this == OriginNotAllowed => onOriginNotAllowed(),
            _ when this == RegionNotInScope => onRegionNotInScope(),
            _ when this == BookmakerNotInRegion => onBookmakerNotInRegion(),
            _ when this == BookmakerNotInPlan => onBookmakerNotInPlan(),
            _ when this == SportNotInPlan => onSportNotInPlan(),
            _ when this == MarketNotInPlan => onMarketNotInPlan(),
            _ when this == ExchangeNotInPlan => onExchangeNotInPlan(),
            _ when this == SchemaNotInScope => onSchemaNotInScope(),
            _ when this == ExchangeHistoryUnavailable => onExchangeHistoryUnavailable(),
            _ when this == FilesNeedWholeScope => onFilesNeedWholeScope(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountSuspended,
        Action onNotInKeyScope,
        Action onProductNotInRegion,
        Action onOriginNotAllowed,
        Action onRegionNotInScope,
        Action onBookmakerNotInRegion,
        Action onBookmakerNotInPlan,
        Action onSportNotInPlan,
        Action onMarketNotInPlan,
        Action onExchangeNotInPlan,
        Action onSchemaNotInScope,
        Action onExchangeHistoryUnavailable,
        Action onFilesNeedWholeScope,
        Action<string> otherwise)
    {
        if (this == AccountSuspended) onAccountSuspended();
        else if (this == NotInKeyScope) onNotInKeyScope();
        else if (this == ProductNotInRegion) onProductNotInRegion();
        else if (this == OriginNotAllowed) onOriginNotAllowed();
        else if (this == RegionNotInScope) onRegionNotInScope();
        else if (this == BookmakerNotInRegion) onBookmakerNotInRegion();
        else if (this == BookmakerNotInPlan) onBookmakerNotInPlan();
        else if (this == SportNotInPlan) onSportNotInPlan();
        else if (this == MarketNotInPlan) onMarketNotInPlan();
        else if (this == ExchangeNotInPlan) onExchangeNotInPlan();
        else if (this == SchemaNotInScope) onSchemaNotInScope();
        else if (this == ExchangeHistoryUnavailable) onExchangeHistoryUnavailable();
        else if (this == FilesNeedWholeScope) onFilesNeedWholeScope();
        else otherwise(Value);
    }
}
