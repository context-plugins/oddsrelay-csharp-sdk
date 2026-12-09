using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Oddsrelay.Core;
using Oddsrelay.Core.Authentication;
using Oddsrelay.Core.Exceptions;
using Oddsrelay.Core.Models;
using Oddsrelay.Core.Request;
using Oddsrelay.Core.Response;
using Oddsrelay.Errors;
using Oddsrelay.Models;
using Oddsrelay.Models.AnyOf;
using Oddsrelay.Requests.Discovery;

namespace Oddsrelay.Api;

/// <summary>
/// Sports, events, venues, regions. Free.
/// </summary>
public sealed class Discovery
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Discovery(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// eventChanges
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V2EventsChangesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EventChangesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The event-state register's ordered log for one region's lane, from <c>since</c> (a snapshot's FIRST <c>meta.since</c>, then each reply's <c>meta.next_since</c>). Free, like <c>/v2/events</c>. Each change carries the FULL row after it (<c>event</c>): replace your row with it whenever its <c>seq</c> is above yours, whatever <c>change</c> says, including values you do not know. A call scans at most 50,000 positions of the log: while <c>meta.more</c> is true call again at once with <c>meta.next_since</c> (a reply can be empty and still have <c>more</c>), then store <c>meta.next_since</c> and call again in about 30 s. Filters run on each change as it was written: send exactly your snapshot's filters. A <c>descriptors</c> change passes <c>sports</c> and <c>leagues</c> when the event passes before or after it (an event that leaves your filters still reaches you with its new row); a <c>kickoff</c> passes a kick-off window when its old or new kick-off is inside; a <c>merged</c> change passes when the merged id does. A kick-off window selects on each change's kick-off at the time of the change: use a fixed window (re-snapshot to move it) or none. On 410 <c>since_expired</c>, snapshot again, then look up with <c>/v2/events/state?eventIds=</c> every id you hold that the new snapshot lacks, before you hide it. Your account's scope is a ceiling, judged before or after each change like <c>sports</c>.
    /// </remarks>
    public Task<V2EventsChangesResponse> EventChanges(EventChangesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/events/changes"),
            [],
            [
                new Param("since", request.Since),
                new Param("region", request.Region),
                new Param("sports", request.Sports),
                new Param("leagues", request.Leagues),
                new Param("eventIds", request.EventIds),
                new Param("commenceTimeFrom", request.CommenceTimeFrom),
                new Param("commenceTimeTo", request.CommenceTimeTo),
                new Param("limit", request.Limit),
                new Param("dateFormat", request.DateFormat),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V2EventsChangesResponse>(),
            EventChangesError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.ApiKeyHeader),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// eventStates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V2EventsStateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EventStatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The event-state register's snapshot: each event's FATE in one region's lane, judged across every venue we read, not only your bookmakers — <c>scheduled</c> (not known to be over or withdrawn), <c>started</c> (pre-match is over), <c>gone</c> (withdrawn, confirmed; not issued yet: the changelog dates its start) or <c>merged</c> (a duplicate of <c>merged_into</c>). Free, like <c>/v2/events</c>; it counts against your flood and in-flight caps. Rows are ordered by id and paged with <c>cursor</c> (300 s); each page is read in one transaction with the log position in <c>meta.since</c>: keep the FIRST page's and follow <c>/v2/events/changes</c> from it with the same <c>region</c> and filters. List your events from raw (<c>/v2/odds/raw</c>), and use these routes for each event's fate: keep an event listed while its state is <c>scheduled</c>, even when raw has no prices for it right now; hide it, but keep its row, while it is <c>started</c>, <c>gone</c> or <c>merged</c>. The register covers the ids raw serves in the lane; an id served only on the matched boards answers in <c>meta.unknown_ids</c>. Your account's scope is a ceiling: rows outside its sports are never returned. The client recipe and the windows table (K, G and C per sport) are in the docs.
    /// </remarks>
    public Task<V2EventsStateResponse> EventStates(EventStatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/events/state"),
            [],
            [
                new Param("region", request.Region),
                new Param("sports", request.Sports),
                new Param("leagues", request.Leagues),
                new Param("eventIds", request.EventIds),
                new Param("states", request.States),
                new Param("commenceTimeFrom", request.CommenceTimeFrom),
                new Param("commenceTimeTo", request.CommenceTimeTo),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
                new Param("dateFormat", request.DateFormat),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V2EventsStateResponse>(),
            EventStatesError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.ApiKeyHeader),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// listBookmakers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V2BookmakersResponseListBookmakers"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBookmakersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Every bookmaker and exchange key the API serves, with its display name, regions and kind. Free. Takes no <c>region</c>: a <c>region</c> parameter is 400.
    /// </remarks>
    public Task<V2BookmakersResponseListBookmakers> ListBookmakers(ListBookmakersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/bookmakers"),
            [],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V2BookmakersResponseListBookmakers>(),
            ListBookmakersError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.ApiKeyHeader),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// listEvents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V2EventsResponseListEvents"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEventsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The events on the matched boards under one sport key or prefix, with the boards carrying each. Free. Paged 250 at a time in (kick-off, id) order; a cursor resumes strictly after the last event it saw, so an event whose kick-off moves across the cursor during a walk can appear twice or be missed: dedupe by <c>id</c> and take a missed event on the next walk. A cursor expires 300 s after it was issued. <c>region</c> missing means <c>uk</c>.
    /// </remarks>
    public Task<V2EventsResponseListEvents> ListEvents(ListEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/events"),
            [],
            [
                new Param("sport", request.Sport),
                new Param("region", request.Region),
                new Param("format", request.Format),
                new Param("dateFormat", request.DateFormat),
                new Param("cursor", request.Cursor),
                new Param("eventIds", request.EventIds),
                new Param("commenceTimeFrom", request.CommenceTimeFrom),
                new Param("commenceTimeTo", request.CommenceTimeTo),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V2EventsResponseListEvents>(),
            ListEventsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.ApiKeyHeader),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// listRegions
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Regions"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRegionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The regions your key covers that have live bookmakers here, with each region's exchanges and coverage model. Free.
    /// </remarks>
    public Task<Regions> ListRegions(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/regions"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Regions>(),
            ListRegionsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.ApiKeyHeader),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// listSports
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V2SportsResponseListSports"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSportsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Every competition on the matched boards, grouped, with the market keys seen under each. Free. Paged 250 rows at a time in (group, key) order; a cursor expires 300 s after it was issued. <c>region</c> missing means <c>uk</c>; discovery is not scoped to your key's regions.
    /// </remarks>
    public Task<V2SportsResponseListSports> ListSports(ListSportsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/sports"),
            [],
            [
                new Param("region", request.Region),
                new Param("format", request.Format),
                new Param("dateFormat", request.DateFormat),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V2SportsResponseListSports>(),
            ListSportsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.ApiKeyHeader),
            requestOptions,
            cancellationToken);
}
