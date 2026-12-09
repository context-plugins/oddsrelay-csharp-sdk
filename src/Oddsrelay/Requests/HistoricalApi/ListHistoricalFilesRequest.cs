using System;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Requests.HistoricalApi;

/// <summary>
/// The inputs of the ListHistoricalFiles operation.
/// </summary>
public sealed record ListHistoricalFilesRequest
{
    /// <summary>
    /// <c>closing</c>, <c>60s</c>, <c>5s</c>, <c>1s</c> or <c>changes</c>; none = every tier. <c>closing</c>, <c>60s</c> and <c>changes</c> are cut nightly; <c>5s</c> and <c>1s</c> by arrangement, listed only where a file exists.
    /// </summary>
    public TierListHistoricalFiles? Tier { get; init; }

    /// <summary>
    /// Comma list: sport directories a value prefixes (or that prefix it).
    /// </summary>
    public string? Sports { get; init; }

    /// <summary>
    /// Files of this UTC day or later (an ISO-8601 instant).
    /// </summary>
    public DateTimeOffset? From { get; init; }

    /// <summary>
    /// Files of this UTC day or earlier (an ISO-8601 instant).
    /// </summary>
    public DateTimeOffset? To { get; init; }

    /// <summary>
    /// <c>uk</c>, the archive's own region (default), or one international code. Each of the 20 international codes is its own archive of its own venues: bookmakers, and in <c>ca</c> also STX (<c>stx_ca</c>, Ontario's betting exchange, as /v2/odds/raw serves it there: its back prices under each market's key, its lay prices under <c>&lt;key&gt;_lay</c>; <c>bookmakersOnly=true</c> leaves it out, and a file's <c>bookmakers_only</c> says whether the file holds its rows), recorded from 2026-11-16T05:50Z, the lane's first checkpoint (its first day 2026-11-16: an instant before that day is 400 <c>date_out_of_range</c> with <c>earliest</c> 2026-11-16T00:00:00.000Z, one inside it before the first checkpoint 404 <c>no_history</c>), <c>gr</c> from its switch-on at 2026-11-16T18:19Z (a <c>gr</c> page asked for before it is empty, and free), with uk's tiers, release lag and rules. Outside the regions your key reads: 403 <c>region_not_in_scope</c>; any other code is 404 <c>unknown_region</c>.
    /// </summary>
    public RegionVariantVqsiro? Region { get; init; }
}
