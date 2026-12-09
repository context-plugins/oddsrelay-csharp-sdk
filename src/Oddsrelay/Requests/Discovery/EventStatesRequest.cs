using Oddsrelay.Core.Validation.Attributes;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Requests.Discovery;

/// <summary>
/// The inputs of the EventStates operation.
/// </summary>
public sealed record EventStatesRequest
{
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
    /// Comma-separated, at most 50 event ids: one page holding each id's own row, plus each merged id's final survivor, deduplicated and ordered by id. <c>sports</c>, <c>leagues</c> and the kick-off window are not applied, and a survivor is returned whatever its sport, window or state; your account's scope still applies. An id with no row here, or outside your scope, is listed in <c>meta.unknown_ids</c>. <c>cursor</c> cannot be sent with it.
    /// </summary>
    public string? EventIds { get; init; }

    /// <summary>
    /// Comma-separated: <c>scheduled</c>, <c>started</c>, <c>gone</c>, <c>merged</c>. Default <c>scheduled</c>; all four with <c>eventIds</c>. Without <c>eventIds</c>, any value but <c>scheduled</c> needs <c>commenceTimeFrom</c> and <c>commenceTimeTo</c> at most 7 days apart. Any other value is 400 <c>bad_request</c>.
    /// </summary>
    public string? States { get; init; }

    /// <summary>
    /// Events kicking off at or after this ISO-8601 instant (no offset = UTC; a fraction of a second rounds up). Not ISO-8601 is 400; on the matched boards a From after To is 400.
    /// </summary>
    public string? CommenceTimeFrom { get; init; }

    /// <summary>
    /// Events kicking off at or before this ISO-8601 instant (no offset = UTC).
    /// </summary>
    public string? CommenceTimeTo { get; init; }

    /// <summary>
    /// Rows per page, 1-1000 (default 1000). Anything else is 400.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public int Limit { get; init; } = 1000;

    /// <summary>
    /// The previous page's <c>meta.next_cursor</c>. This route sends no <c>X-Next-Cursor</c> header: page with the envelope. A cursor is bound to no account and expires 300 s after it was issued: 400 <c>cursor expired: start again from the first page</c>; any other shape 400 <c>cursor not recognised: start again from the first page</c>. With <c>eventIds</c> (always one page) it is 400.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// <c>iso</c> (default, second-precision ISO-8601 UTC) or <c>unix</c> (epoch seconds) for <c>commence_time</c>, <c>from_commence_time</c>, <c>state_since</c>, <c>first_seen</c>, <c>at</c> and <c>meta.as_of</c>. <c>board_version</c>, <c>X-OddsRelay-Version</c> and <c>meta.processed_at</c> never change.
    /// </summary>
    public DateFormatVariantKwnvlu? DateFormat { get; init; }
}
