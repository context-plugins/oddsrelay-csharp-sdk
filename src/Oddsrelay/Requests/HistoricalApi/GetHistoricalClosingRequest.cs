using System;
using Oddsrelay.Core.Validation.Attributes;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Requests.HistoricalApi;

/// <summary>
/// The inputs of the GetHistoricalClosing operation.
/// </summary>
public sealed record GetHistoricalClosingRequest
{
    /// <summary>
    /// A UTC day, <c>YYYY-MM-DD</c>, from 2026-10-15 (the recorded data starts 2026-10-17) to the day of the archive's newest instant (a later day is 400 <c>date_out_of_range</c>, with <c>latest</c>): a day's closing lines are cut the night after it.
    /// </summary>
    public required DateTimeOffset Date { get; init; }

    /// <summary>
    /// Comma list, up to 20: a sport key or the start of one (<c>soccer</c>, <c>soccer_premier_league</c>), matched against each event's <c>sport_key</c>, never its <c>competition_key</c>; on the snapshot route a sport name (<c>football</c>) too. Required (The Odds API's historical snapshots are per sport too).
    /// </summary>
    public required string Sports { get; init; }

    /// <summary>
    /// <c>uk</c>, the archive's own region (default), or one international code. Each of the 20 international codes is its own archive of its own venues: bookmakers, and in <c>ca</c> also STX (<c>stx_ca</c>, Ontario's betting exchange, as /v2/odds/raw serves it there: its back prices under each market's key, its lay prices under <c>&lt;key&gt;_lay</c>; <c>bookmakersOnly=true</c> leaves it out, and a file's <c>bookmakers_only</c> says whether the file holds its rows), recorded from 2026-11-16T05:50Z, the lane's first checkpoint (its first day 2026-11-16: an instant before that day is 400 <c>date_out_of_range</c> with <c>earliest</c> 2026-11-16T00:00:00.000Z, one inside it before the first checkpoint 404 <c>no_history</c>), <c>gr</c> from its switch-on at 2026-11-16T18:19Z (a <c>gr</c> page asked for before it is empty, and free), with uk's tiers, release lag and rules. Outside the regions your key reads: 403 <c>region_not_in_scope</c>; any other code is 404 <c>unknown_region</c>.
    /// </summary>
    public RegionVariantVqsiro? Region { get; init; }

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
    /// Events per page, 1-50 (default 50): the page one price buys.
    /// </summary>
    [Minimum(1)]
    [Maximum(50)]
    public int Limit { get; init; } = 50;

    /// <summary>
    /// The previous page's <c>meta.next_cursor</c> (or <c>X-Next-Cursor</c>). A cursor is bound to no account and expires 300 s after it was issued: 400 <c>cursor expired: start again from the first page</c>; any other shape 400 <c>cursor not recognised: start again from the first page</c>.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// <c>true</c> (also <c>1</c>, <c>yes</c>, <c>on</c>): price this exact request instead of serving it. 200 <c>{cost, remaining, rate_card}</c>, free, every check before the price still applies; any other value is an ordinary request.
    /// </summary>
    public string? Quote { get; init; }
}
