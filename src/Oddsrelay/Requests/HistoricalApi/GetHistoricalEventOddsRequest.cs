using System;
using Oddsrelay.Core.Validation.Attributes;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Requests.HistoricalApi;

/// <summary>
/// The inputs of the GetHistoricalEventOdds operation.
/// </summary>
public sealed record GetHistoricalEventOddsRequest
{
    /// <summary>
    /// The event id (an id since merged away answers as its survivor).
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The window's start, ISO-8601 to the millisecond, from 2026-10-15T00:00:00Z (the recorded data starts 2026-10-17T00:00:00Z) to the archive's newest instant.
    /// </summary>
    public required DateTimeOffset From { get; init; }

    /// <summary>
    /// The window's end (default: <c>from</c> + 24 h, or the archive's newest instant if that is earlier). At most 24 hours after <c>from</c>, and never after the archive's newest instant (400 <c>date_out_of_range</c>, with <c>latest</c>).
    /// </summary>
    public DateTimeOffset? To { get; init; }

    /// <summary>
    /// <c>uk</c>, the archive's own region (default), or one international code. Each of the 20 international codes is its own archive of its own venues: bookmakers, and in <c>ca</c> also STX (<c>stx_ca</c>, Ontario's betting exchange, as /v2/odds/raw serves it there: its back prices under each market's key, its lay prices under <c>&lt;key&gt;_lay</c>; <c>bookmakersOnly=true</c> leaves it out, and a file's <c>bookmakers_only</c> says whether the file holds its rows), recorded from 2026-11-16T05:50Z, the lane's first checkpoint (its first day 2026-11-16: an instant before that day is 400 <c>date_out_of_range</c> with <c>earliest</c> 2026-11-16T00:00:00.000Z, one inside it before the first checkpoint 404 <c>no_history</c>), <c>gr</c> from its switch-on at 2026-11-16T18:19Z (a <c>gr</c> page asked for before it is empty, and free), with uk's tiers, release lag and rules. Outside the regions your key reads: 403 <c>region_not_in_scope</c>; any other code is 404 <c>unknown_region</c>.
    /// </summary>
    public RegionVariantVqsiro? Region { get; init; }

    /// <summary>
    /// <c>decimal</c> (default) or <c>american</c> (a signed integer; null for a price at or below 1.0). <c>standard</c> and <c>dutching</c> serve decimal only: anything else is 400.
    /// </summary>
    public OddsFormatVariantAcddzc? OddsFormat { get; init; }

    /// <summary>
    /// Comma list of bookmaker keys (<c>/v2/bookmakers</c>), up to 40; none = every bookmaker. An exchange here is 400 naming <c>exchanges</c>.
    /// </summary>
    public string? Bookmakers { get; init; }

    /// <summary>
    /// Comma list of exchange keys (<c>/v2/bookmakers</c>), up to 4. While exchange history is switched off, any exchange here is 403 <c>exchange_history_unavailable</c>; beside <c>bookmakersOnly=true</c> it is 400.
    /// </summary>
    public string? Exchanges { get; init; }

    /// <summary>
    /// Comma list of raw's market keys (<c>h2h</c>, <c>over_under</c>, <c>handicap</c>, …; never the matched boards' <c>totals</c>), up to 20: a key raw does not carry matches nothing, and venues and markets outside it are left out.
    /// </summary>
    public string? Markets { get; init; }

    /// <summary>
    /// <c>true</c>: exchanges alone. While exchange history is switched off, <c>true</c> is 403 <c>exchange_history_unavailable</c>; beside <c>bookmakersOnly=true</c> it is 400.
    /// </summary>
    public ExchangesOnlyVariantOmqhuy? ExchangesOnly { get; init; }

    /// <summary>
    /// <c>true</c>: bookmakers alone, no exchange — the answer this route gave before exchanges were added. Default <c>false</c> (bookmakers and exchanges; BETDAQ never). <c>true</c> or <c>false</c>, else 400; <c>true</c> beside <c>exchanges</c> or <c>exchangesOnly=true</c> is 400.
    /// </summary>
    public BookmakersOnlyVariantByvjxx? BookmakersOnly { get; init; }

    /// <summary>
    /// Rows per page, 1-5000 (default 5000): the page one price buys. A page never splits one board version, so it can hold a few more.
    /// </summary>
    [Minimum(1)]
    [Maximum(5000)]
    public int Limit { get; init; } = 5000;

    /// <summary>
    /// The previous page's <c>meta.next_cursor</c> (or <c>X-Next-Cursor</c>). A cursor is bound to no account and expires 300 s after it was issued: 400 <c>cursor expired: start again from the first page</c>; any other shape 400 <c>cursor not recognised: start again from the first page</c>.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// <c>true</c> (also <c>1</c>, <c>yes</c>, <c>on</c>): price this exact request instead of serving it. 200 <c>{cost, remaining, rate_card}</c>, free, every check before the price still applies; any other value is an ordinary request.
    /// </summary>
    public string? Quote { get; init; }
}
