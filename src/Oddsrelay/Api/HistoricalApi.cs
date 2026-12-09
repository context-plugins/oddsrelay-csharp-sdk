using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Oddsrelay.Core;
using Oddsrelay.Core.Authentication;
using Oddsrelay.Core.Exceptions;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Core.Request;
using Oddsrelay.Core.Response;
using Oddsrelay.Errors;
using Oddsrelay.Models;
using Oddsrelay.Models.AnyOf;
using Oddsrelay.Requests.HistoricalApi;

namespace Oddsrelay.Api;

/// <summary>
/// Historical odds, bookmakers and exchanges (<c>bookmakersOnly=true</c>: bookmakers alone): the board as of any instant since 2026-10-17 (nothing before 2026-10-15 is ever served), event histories, closing lines, bulk files. Released a UTC day at a time, the night after it (a later instant is 400 <c>date_out_of_range</c> with <c>latest</c>). Priced in tokens by /v2/pricing <c>regions.uk.historical</c> (an international region: its own <c>regions..historical</c> block). Each of the 20 international codes is its own archive of its own venues: bookmakers, and in <c>ca</c> also STX (<c>stx_ca</c>, Ontario's betting exchange, as /v2/odds/raw serves it there: its back prices under each market's key, its lay prices under <c>_lay</c>; <c>bookmakersOnly=true</c> leaves it out, and a file's <c>bookmakers_only</c> says whether the file holds its rows), recorded from 2026-11-16T05:50Z, the lane's first checkpoint (its first day 2026-11-16: an instant before that day is 400 <c>date_out_of_range</c> with <c>earliest</c> 2026-11-16T00:00:00.000Z, one inside it before the first checkpoint 404 <c>no_history</c>), <c>gr</c> from its switch-on at 2026-11-16T18:19Z (a <c>gr</c> page asked for before it is empty, and free), with uk's tiers, release lag and rules. Exchanges (Betfair Exchange, Smarkets and Matchbook) are recorded from 2026-10-17 (the first whole day is 2026-10-18): each outcome's best back price, best lay price and <c>available</c> (the stake at the best lay) — no ladder, no traded volume; snapshots of an instant from 2026-11-06 17:53 UTC on also carry <c>back_available</c> (the stake at the best back), change rows do not. BETDAQ, which closed on 2026-10-21, is in no answer. The bulk files and the closing lines hold exchanges too (a file's <c>bookmakers_only</c> says whether it holds bookmakers alone). The event <c>id</c> is the only safe join between a bulk file, a history reply and the live routes: a file row's <c>sport_key</c> is the league recorded when the row was cut, a reply's the league the id is served with, and the two can differ.
/// </summary>
public sealed class HistoricalApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal HistoricalApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// getHistoricalClosing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V2HistoricalClosingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHistoricalClosingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// For every event that started on the UTC day <c>date</c> in <c>sports</c> — matched against the event's held <c>sport_key</c> (the key or its start), as on the snapshot route, and never against <c>competition_key</c> or a sport name (<c>football</c> selects nothing, <c>soccer</c> all of soccer) — (bookmakers and exchanges — <c>bookmakersOnly=true</c>: bookmakers alone; BETDAQ never): each bookmaker's each outcome's line on the event's kick-off day (UTC) up to kick-off — when it was first seen that day and its price then (<c>open_at</c>, <c>open_price</c>: 00:00 if it was already listed; <c>first_seen</c> is the same instant), its last state before kick-off (<c>close_at</c>, <c>close_price</c>), its <c>high</c> and <c>low</c> and how many times it moved (<c>moves</c>) over that day up to kick-off, when it was <c>last_seen</c>, and whether it was still on the board after kick-off (<c>inplay_seen</c>); <c>ord</c> numbers outcomes of one name in one market. Each event names itself as the snapshot does (its held <c>sport_key</c>/<c>sport_title</c>, a race's <c>venue</c> — the proven course on days before the archive recorded one — or a teamless event's <c>event_name</c>). Nested as the raw board nests (event &gt; bookmakers &gt; markets &gt; outcomes); paged by event (sport, kick-off, id), at most 50 events a page. A day's closing lines are cut the night after it (the release lag).
    /// <para>
    /// <b>Checks, in this order</b> (the live feed's own): the per-address shield, the key, the flood cap, a suspended account, a browser key's website, the API version; <c>region</c> (uk or one international code; outside the regions your key reads 403 <c>region_not_in_scope</c>), <c>historical</c> in the key; the parameters (each one this route reads, once) and their values; the instant(s); the venues (400 unknown, 403 outside your plan, 403 <c>exchange_history_unavailable</c> for any exchange while exchange history is switched off; <c>bookmakersOnly=true</c> beside an exchange filter is 400); your account's scope (403 with <c>valid</c>; a sport, market or venue left out is the scope's list); <c>quote=true</c>; the price (402).
    /// </para>
    /// <para>
    /// <b>Price</b>: /v2/pricing <c>regions.uk.historical.closing</c> (an international <c>region</c>: its own <c>regions..historical.closing</c>) tokens a page with events; a page with none, a 304 and <c>quote=true</c> are free. Free closing: at the owner's setting /v2/pricing <c>regions.uk.historical.free_closing_days</c> (N), closing lines from the last N complete UTC days before the archive's newest day cost 0 on this route — off today (N is 0); the closing files keep their price.
    /// </para>
    /// </remarks>
    public Task<V2HistoricalClosingResponse> GetHistoricalClosing(GetHistoricalClosingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/historical/closing"),
            [],
            [
                new Param("date", request.Date.ToDate()),
                new Param("sports", request.Sports),
                new Param("region", request.Region),
                new Param("bookmakers", request.Bookmakers),
                new Param("exchanges", request.Exchanges),
                new Param("markets", request.Markets),
                new Param("exchangesOnly", request.ExchangesOnly),
                new Param("bookmakersOnly", request.BookmakersOnly),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
                new Param("quote", request.Quote),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V2HistoricalClosingResponse>(),
            GetHistoricalClosingError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.ApiKeyHeader),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// getHistoricalEventOdds
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V2HistoricalEventsOddsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHistoricalEventOddsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Every price change of one event from <c>from</c> to <c>to</c> (at most 24 hours), bookmakers and exchanges (<c>bookmakersOnly=true</c>: bookmakers alone; BETDAQ never), as rows: first the event's prices at <c>from</c>, then one row per outcome per board version it changed in, in time order. Ids merged with the event are followed too (<c>meta.ids</c>). A recording gap is listed in <c>meta.gaps</c>. Fold the rows in order to hold the event's prices at any instant of the window. Pages by <c>cursor</c>, at most 5,000 rows a page (a page never splits a board version, so it can hold a few more). THE RELEASE LAG: history is released a UTC day at a time, cut the night after the day; the newest instant served is the archive's newest checkpoint's board version plus one hour, and a later one is 400 <c>date_out_of_range</c> with <c>latest</c>.
    /// <para>
    /// <b>Checks, in this order</b> (the live feed's own): the per-address shield, the key, the flood cap, a suspended account, a browser key's website, the API version; <c>region</c> (uk or one international code; outside the regions your key reads 403 <c>region_not_in_scope</c>), <c>historical</c> in the key; the parameters (each one this route reads, once) and their values; the instant(s); the venues (400 unknown, 403 outside your plan, 403 <c>exchange_history_unavailable</c> for any exchange while exchange history is switched off; <c>bookmakersOnly=true</c> beside an exchange filter is 400); your account's scope (403 with <c>valid</c>; a sport, market or venue left out is the scope's list); <c>quote=true</c>; the price (402); the event's sport inside your account's scope (403 <c>sport_not_in_plan</c>).
    /// </para>
    /// <para>
    /// <b>Price</b>: /v2/pricing <c>regions.uk.historical.event</c> (an international <c>region</c>: its own <c>regions..historical.event</c>) tokens a page with rows; a page with none, a 304 and <c>quote=true</c> are free.
    /// </para>
    /// </remarks>
    public Task<V2HistoricalEventsOddsResponse> GetHistoricalEventOdds(GetHistoricalEventOddsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/historical/events/{id}/odds"),
            [new TemplateParam("id", request.Id)],
            [
                new Param("from", request.From.ToIso8601()),
                new Param("to", request.To?.ToIso8601()),
                new Param("region", request.Region),
                new Param("oddsFormat", request.OddsFormat),
                new Param("bookmakers", request.Bookmakers),
                new Param("exchanges", request.Exchanges),
                new Param("markets", request.Markets),
                new Param("exchangesOnly", request.ExchangesOnly),
                new Param("bookmakersOnly", request.BookmakersOnly),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
                new Param("quote", request.Quote),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V2HistoricalEventsOddsResponse>(),
            GetHistoricalEventOddsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.ApiKeyHeader),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// getHistoricalFile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BinaryContent"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHistoricalFileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The file's bytes, <c>application/gzip</c> (a gzip CSV: save it as it comes, do not decompress in transit), with <c>Content-Disposition: attachment</c>; every bookmaker and exchange of its sport (BETDAQ never; its listing's <c>bookmakers_only</c> says whether it holds bookmakers alone). A day file never changes once cut, so it is sent with a long private cache, <c>Cache-Control: private, max-age=86400, immutable</c> (a re-cut changes its <c>ETag</c>). A day before 2026-10-15 is 400 <c>date_out_of_range</c>; an unknown file 404 <c>not_found</c>. A day file holds every bookmaker and market of its sport, so an account whose scope narrows <c>historical</c>, or whose plan names a bookmaker list, is 403 <c>files_need_whole_scope</c> (contact OddsRelay to arrange files). THE DOWNLOAD CAP: a download is sent at a capped rate, and only so many run at once for an account and in all; one more is 429 <c>too_many_downloads</c> with <c>Retry-After</c>, answered at once (it never waits): retry after that many seconds.
    /// <para>
    /// <b>Price</b>: /v2/pricing <c>regions.uk.historical.file_per_mb</c> (an international <c>region</c>: its own <c>regions..historical.file_per_mb</c>) tokens per started 1,000,000 bytes served (the listing's <c>size</c>); <c>quote=true</c> prices it, free; a 304 is free.
    /// </para>
    /// </remarks>
    public Task<BinaryContent> GetHistoricalFile(GetHistoricalFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/historical/files/{tier}/{sport}/{file}"),
            [
                new TemplateParam("tier", request.Tier),
                new TemplateParam("sport", request.Sport),
                new TemplateParam("file", request.File),
            ],
            [new Param("region", request.Region), new Param("quote", request.Quote)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            BinaryResponse.Instance,
            GetHistoricalFileError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.ApiKeyHeader),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// getHistoricalRaw
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V2HistoricalOddsRawResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHistoricalRawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <c>/v2/odds/raw</c> as it was served at <c>date</c>, bookmakers and exchanges (<c>bookmakersOnly=true</c>: bookmakers alone; BETDAQ never): the same envelope and the same event objects, cut to <c>sports</c> and paged the same way (by kick-off, then id; at most 250 events a page), plus <c>historical</c>, <c>timestamp</c> (the board version used: the latest at or before <c>date</c>), <c>previous_timestamp</c>, <c>next_timestamp</c> and <c>complete</c>. <c>sport_key</c>, <c>sport_title</c> and <c>competition_key</c> are the ones the live feed served the event: its first league and competition, held for the event's life (an event last served before 2026-11-13 12:45 UTC has none held: its league as recorded and <c>competition_key</c> null). The <c>sports</c> filter selects on <c>sport_key</c> (the key or its start) and the sport name (<c>football</c>), not on <c>competition_key</c> as the live feed's does: to get one competition, ask its league's key and keep the events whose <c>competition_key</c> is the competition's — the English Premier League is <c>sports=soccer_premier_league</c> (every league named Premier League: 56 events at 2026-11-16T12:00:00Z, the 21 English ones with <c>competition_key</c> <c>soccer_english_premier_league</c>), or <c>sports=soccer</c> for every league its events were first served under. An event last served before 2026-11-13 12:45 UTC has <c>competition_key</c> null. A race names its course (<c>venue</c>) as the live feed spells it; one recorded before 2026-11-13 12:49 UTC carries it only where the archive proves it (23,035 of 24,262 races 2026-10-15 to 2026-11-12; the rest carry no <c>venue</c>). <c>previous_ids</c> are the merges known at that instant. Served gzip only. THE RELEASE LAG: history is released a UTC day at a time, cut the night after the day; the newest instant served is the archive's newest checkpoint's board version plus one hour, and a later one is 400 <c>date_out_of_range</c> with <c>latest</c>.
    /// <para>
    /// <b>Checks, in this order</b> (the live feed's own): the per-address shield, the key, the flood cap, a suspended account, a browser key's website, the API version; <c>region</c> (uk or one international code; outside the regions your key reads 403 <c>region_not_in_scope</c>), <c>historical</c> in the key; the parameters (each one this route reads, once) and their values; the instant(s); the venues (400 unknown, 403 outside your plan, 403 <c>exchange_history_unavailable</c> for any exchange while exchange history is switched off; <c>bookmakersOnly=true</c> beside an exchange filter is 400); your account's scope (403 with <c>valid</c>; a sport, market or venue left out is the scope's list); <c>quote=true</c>; the price (402).
    /// </para>
    /// <para>
    /// <b>Price</b>: /v2/pricing <c>regions.uk.historical.snapshot</c> (an international <c>region</c>: its own <c>regions..historical.snapshot</c>) tokens a page with events; a page with none, a 304 and <c>quote=true</c> are free.
    /// </para>
    /// </remarks>
    public Task<V2HistoricalOddsRawResponse> GetHistoricalRaw(GetHistoricalRawRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/historical/odds/raw"),
            [],
            [
                new Param("date", request.Date.ToIso8601()),
                new Param("sports", request.Sports),
                new Param("region", request.Region),
                new Param("format", request.Format),
                new Param("oddsFormat", request.OddsFormat),
                new Param("dateFormat", request.DateFormat),
                new Param("bookmakers", request.Bookmakers),
                new Param("exchanges", request.Exchanges),
                new Param("markets", request.Markets),
                new Param("eventIds", request.EventIds),
                new Param("exchangesOnly", request.ExchangesOnly),
                new Param("bookmakersOnly", request.BookmakersOnly),
                new Param("includeLiquidity", request.IncludeLiquidity),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
                new Param("quote", request.Quote),
            ],
            [new HeaderParam("Accept-Encoding", request.AcceptEncoding)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V2HistoricalOddsRawResponse>(),
            GetHistoricalRawError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.ApiKeyHeader),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// listHistoricalFiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FilesEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListHistoricalFilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Betfair's model: the archive cut into one gzip CSV per tier, sport and UTC day, every bookmaker and exchange (BETDAQ never; each file's <c>bookmakers_only</c> says whether it holds bookmakers alone) — <c>closing</c> (the closing lines), <c>60s</c> (the board as it stood at each whole minute) and <c>changes</c> (every price change), cut the night after the day (the release lag); <c>5s</c> and <c>1s</c> (the board as it stood at each 5-second mark or at each second) are cut by arrangement and listed only where a file exists. Each CSV row names its event's <c>venue</c> (a race's course) and <c>event_name</c> (a teamless event's name) in two columns after <c>op</c> (<c>changes</c>, <c>60s</c>, <c>5s</c>, <c>1s</c>) or <c>inplay_seen</c> (<c>closing</c>), empty when the event has neither, from 2026-11-13 (event identity); on 2026-11-13 itself a race carries its course only where it was recorded (from 12:49 UTC, and not on a card listed earlier whose prices did not move after), and no day before carries the columns: an archived file is never rewritten, and the JSON routes (snapshot, event history, closing) serve every course the archive proves for those days. An <c>in_play</c> column, where present, stays last. Lists each file with its size and its price; download it from its <c>url</c>. Free. A day file holds every bookmaker and market of its sport, so an account whose scope narrows <c>historical</c>, or whose plan names a bookmaker list, is 403 <c>files_need_whole_scope</c> (contact OddsRelay to arrange files).
    /// <para>
    /// <b>Checks, in this order</b> (the live feed's own): the per-address shield, the key, the flood cap, a suspended account, a browser key's website, the API version; <c>region</c> (uk or one international code; outside the regions your key reads 403 <c>region_not_in_scope</c>), <c>historical</c> in the key; the parameters (each one this route reads, once); your account's scope or your plan's bookmaker list narrowing it (403 <c>files_need_whole_scope</c>); <c>tier</c>, then <c>from</c> and <c>to</c>.
    /// </para>
    /// </remarks>
    public Task<FilesEnvelope> ListHistoricalFiles(ListHistoricalFilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/historical/files"),
            [],
            [
                new Param("tier", request.Tier),
                new Param("sports", request.Sports),
                new Param("from", request.From?.ToIso8601()),
                new Param("to", request.To?.ToIso8601()),
                new Param("region", request.Region),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FilesEnvelope>(),
            ListHistoricalFilesError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.ApiKeyHeader),
            requestOptions,
            cancellationToken);
}
