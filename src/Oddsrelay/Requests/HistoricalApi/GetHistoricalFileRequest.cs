using System.ComponentModel.DataAnnotations;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Requests.HistoricalApi;

/// <summary>
/// The inputs of the GetHistoricalFile operation.
/// </summary>
public sealed record GetHistoricalFileRequest
{
    /// <summary>
    /// <c>closing</c>, <c>60s</c> and <c>changes</c> nightly; <c>5s</c> and <c>1s</c> where cut by arrangement.
    /// </summary>
    public required TierGetHistoricalFile Tier { get; init; }

    public required string Sport { get; init; }

    [RegularExpression("^[0-9]{4}-[0-9]{2}-[0-9]{2}\\.csv\\.gz$")]
    public required string File { get; init; }

    /// <summary>
    /// <c>uk</c>, the archive's own region (default), or one international code. Each of the 20 international codes is its own archive of its own venues: bookmakers, and in <c>ca</c> also STX (<c>stx_ca</c>, Ontario's betting exchange, as /v2/odds/raw serves it there: its back prices under each market's key, its lay prices under <c>&lt;key&gt;_lay</c>; <c>bookmakersOnly=true</c> leaves it out, and a file's <c>bookmakers_only</c> says whether the file holds its rows), recorded from 2026-11-16T05:50Z, the lane's first checkpoint (its first day 2026-11-16: an instant before that day is 400 <c>date_out_of_range</c> with <c>earliest</c> 2026-11-16T00:00:00.000Z, one inside it before the first checkpoint 404 <c>no_history</c>), <c>gr</c> from its switch-on at 2026-11-16T18:19Z (a <c>gr</c> page asked for before it is empty, and free), with uk's tiers, release lag and rules. Outside the regions your key reads: 403 <c>region_not_in_scope</c>; any other code is 404 <c>unknown_region</c>.
    /// </summary>
    public RegionVariantVqsiro? Region { get; init; }

    /// <summary>
    /// <c>true</c> (also <c>1</c>, <c>yes</c>, <c>on</c>): price this exact request instead of serving it. 200 <c>{cost, remaining, rate_card}</c>, free, every check before the price still applies; any other value is an ordinary request.
    /// </summary>
    public string? Quote { get; init; }
}
