using System.ComponentModel.DataAnnotations;
using Oddsrelay.Core.Validation.Attributes;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Requests.Discovery;

/// <summary>
/// The inputs of the EventChanges operation.
/// </summary>
public sealed record EventChangesRequest
{
    /// <summary>
    /// Required: the position to follow from, <c>meta.since</c> of a snapshot's FIRST page or the previous call's <c>meta.next_since</c>. Missing is 400 <c>missing_param</c>; not of the form <c>&lt;epoch&gt;.&lt;seq&gt;</c> 400 <c>bad_request</c>; one this lane can no longer serve 410 <c>since_expired</c> with <c>oldest_since</c>.
    /// </summary>
    [RegularExpression("^[0-9a-fA-F]{8}\\.[0-9]+$")]
    public required string Since { get; init; }

    /// <summary>
    /// ONE lowercase region code; missing means <c>uk</c>. Event ids are shared across regions wherever the two listings can be matched: a fixture <c>uk</c> lists carries its <c>uk</c> id on any other region, and an id merged across regions keeps answering in <c>previous_ids</c> on its own region's routes. Not matched across regions yet, so served under their own region's id: horse and greyhound racing, outright markets, virtual games, and a fixture two regions list too differently to join. <c>since</c> tokens still belong to one lane: <c>uk</c>, or every other region. A comma list, the parameter sent twice or an uppercase code is 400 <c>bad_request</c>; an unknown code, one another service answers, or one whose lane is not switched on here is 404 <c>unknown_region</c>.
    /// </summary>
    public string? Region { get; init; }

    /// <summary>
    /// Comma-separated, at most 20, lowercased, judged exactly as raw's <c>sports</c>: a row passes when its <c>sport_key</c> starts with a value, its sport name (<c>football</c>) equals one, its competition is the one a competition key names, or a key one of its venues files it under starts with a value. Unknown is 400 <c>unknown_sport</c> with <c>valid</c>. Inside your account's scope (the sports of the products your key holds); outside, 403 <c>sport_not_in_plan</c>.
    /// </summary>
    public string? Sports { get; init; }

    /// <summary>
    /// Comma-separated, at most 40: competition names (an event's league or <c>sport_title</c>), lowercased. Not checked against a catalogue.
    /// </summary>
    public string? Leagues { get; init; }

    /// <summary>
    /// Comma-separated, at most 50 event ids: only their changes. Add a survivor when one of yours is merged.
    /// </summary>
    public string? EventIds { get; init; }

    /// <summary>
    /// Events kicking off at or after this ISO-8601 instant (no offset = UTC; a fraction of a second rounds up). Not ISO-8601 is 400; on the matched boards a From after To is 400.
    /// </summary>
    public string? CommenceTimeFrom { get; init; }

    /// <summary>
    /// Events kicking off at or before this ISO-8601 instant (no offset = UTC).
    /// </summary>
    public string? CommenceTimeTo { get; init; }

    /// <summary>
    /// Changes per call, 1-5000 (default 1000). Anything else is 400.
    /// </summary>
    [Minimum(1)]
    [Maximum(5000)]
    public int Limit { get; init; } = 1000;

    /// <summary>
    /// <c>iso</c> (default, second-precision ISO-8601 UTC) or <c>unix</c> (epoch seconds) for <c>commence_time</c>, <c>from_commence_time</c>, <c>state_since</c>, <c>first_seen</c>, <c>at</c> and <c>meta.as_of</c>. <c>board_version</c>, <c>X-OddsRelay-Version</c> and <c>meta.processed_at</c> never change.
    /// </summary>
    public DateFormatVariantKwnvlu? DateFormat { get; init; }
}
