# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [OddsrelayClient](src/Oddsrelay/OddsrelayClient.cs)

## AccountApi

> Source: [AccountApi](src/Oddsrelay/Api/AccountApi.cs)

<details>
<summary><code>Task&lt;V2PricingResponse&gt; GetPricing(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The price table every call is priced from, byte for byte. Free. `ETag` is its SHA-256 (`-gz` on the gzip copy); 304 on a match. Gzip unless refused.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccountApi.GetPricing();
    // TODO: Handle 'response' of type V2PricingResponse
}
catch (ApiException<GetPricingError> ex)
{
    if (ex.Error.TryGetError400(out var error))
    {
        // TODO: Handle 'error' of type Error400
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V2PricingResponse](src/Oddsrelay/Models/V2PricingResponse.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[GetPricingError](src/Oddsrelay/Errors/GetPricingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Usage&gt; GetUsage(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Free, flood-capped, and answered for a SUSPENDED account too (it shows the reason). Plain JSON. `scope` and `scope_version` are your account's scope (both null when it has none); `key.products` is your key's products within it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccountApi.GetUsage();
    // TODO: Handle 'response' of type Usage
}
catch (ApiException<GetUsageError> ex)
{
    if (ex.Error.TryGetError400(out var error))
    {
        // TODO: Handle 'error' of type Error400
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Usage](src/Oddsrelay/Models/Usage.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[GetUsageError](src/Oddsrelay/Errors/GetUsageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Discovery

> Source: [Discovery](src/Oddsrelay/Api/Discovery.cs)

<details>
<summary><code>Task&lt;V2EventsChangesResponse&gt; EventChanges(EventChangesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The event-state register's ordered log for one region's lane, from `since` (a snapshot's FIRST `meta.since`, then each reply's `meta.next_since`). Free, like `/v2/events`. Each change carries the FULL row after it (`event`): replace your row with it whenever its `seq` is above yours, whatever `change` says, including values you do not know. A call scans at most 50,000 positions of the log: while `meta.more` is true call again at once with `meta.next_since` (a reply can be empty and still have `more`), then store `meta.next_since` and call again in about 30 s. Filters run on each change as it was written: send exactly your snapshot's filters. A `descriptors` change passes `sports` and `leagues` when the event passes before or after it (an event that leaves your filters still reaches you with its new row); a `kickoff` passes a kick-off window when its old or new kick-off is inside; a `merged` change passes when the merged id does. A kick-off window selects on each change's kick-off at the time of the change: use a fixed window (re-snapshot to move it) or none. On 410 `since_expired`, snapshot again, then look up with `/v2/events/state?eventIds=` every id you hold that the new snapshot lacks, before you hide it. Your account's scope is a ceiling, judged before or after each change like `sports`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Discovery.EventChanges(new EventChangesRequest
    {
        Since = "3fa9c1d2.1840221",
        Region = "uk",
        Sports = "tennis",
        CommenceTimeFrom = "2026-09-17T12:00:00Z",
        CommenceTimeTo = "2026-09-17T23:59:59Z",
    });
    // TODO: Handle 'response' of type V2EventsChangesResponse
}
catch (ApiException<EventChangesError> ex)
{
    if (ex.Error.TryGetError4032(out var error))
    {
        // TODO: Handle 'error' of type Error4032
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EventChangesRequest](src/Oddsrelay/Requests/Discovery/EventChangesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V2EventsChangesResponse](src/Oddsrelay/Models/V2EventsChangesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[EventChangesError](src/Oddsrelay/Errors/EventChangesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V2EventsStateResponse&gt; EventStates(EventStatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The event-state register's snapshot: each event's FATE in one region's lane, judged across every venue we read, not only your bookmakers — `scheduled` (not known to be over or withdrawn), `started` (pre-match is over), `gone` (withdrawn, confirmed; not issued yet: the changelog dates its start) or `merged` (a duplicate of `merged_into`). Free, like `/v2/events`; it counts against your flood and in-flight caps. Rows are ordered by id and paged with `cursor` (300 s); each page is read in one transaction with the log position in `meta.since`: keep the FIRST page's and follow `/v2/events/changes` from it with the same `region` and filters. List your events from raw (`/v2/odds/raw`), and use these routes for each event's fate: keep an event listed while its state is `scheduled`, even when raw has no prices for it right now; hide it, but keep its row, while it is `started`, `gone` or `merged`. The register covers the ids raw serves in the lane; an id served only on the matched boards answers in `meta.unknown_ids`. Your account's scope is a ceiling: rows outside its sports are never returned. The client recipe and the windows table (K, G and C per sport) are in the docs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Discovery.EventStates(new EventStatesRequest
    {
        Region = "uk",
        Sports = "tennis",
        States = "scheduled",
        CommenceTimeFrom = "2026-09-17T12:00:00Z",
        CommenceTimeTo = "2026-09-17T23:59:59Z",
    });
    // TODO: Handle 'response' of type V2EventsStateResponse
}
catch (ApiException<EventStatesError> ex)
{
    if (ex.Error.TryGetError4032(out var error))
    {
        // TODO: Handle 'error' of type Error4032
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EventStatesRequest](src/Oddsrelay/Requests/Discovery/EventStatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V2EventsStateResponse](src/Oddsrelay/Models/V2EventsStateResponse.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[EventStatesError](src/Oddsrelay/Errors/EventStatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V2BookmakersResponseListBookmakers&gt; ListBookmakers(ListBookmakersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every bookmaker and exchange key the API serves, with its display name, regions and kind. Free. Takes no `region`: a `region` parameter is 400.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Discovery.ListBookmakers(new ListBookmakersRequest());
    // TODO: Handle 'response' of type V2BookmakersResponseListBookmakers
}
catch (ApiException<ListBookmakersError> ex)
{
    if (ex.Error.TryGetError429(out var error))
    {
        // TODO: Handle 'error' of type Error429
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBookmakersRequest](src/Oddsrelay/Requests/Discovery/ListBookmakersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V2BookmakersResponseListBookmakers](src/Oddsrelay/Models/AnyOf/V2BookmakersResponseListBookmakers.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[ListBookmakersError](src/Oddsrelay/Errors/ListBookmakersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V2EventsResponseListEvents&gt; ListEvents(ListEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The events on the matched boards under one sport key or prefix, with the boards carrying each. Free. Paged 250 at a time in (kick-off, id) order; a cursor resumes strictly after the last event it saw, so an event whose kick-off moves across the cursor during a walk can appear twice or be missed: dedupe by `id` and take a missed event on the next walk. A cursor expires 300 s after it was issued. `region` missing means `uk`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Discovery.ListEvents(new ListEventsRequest
    {
        Sport = "tennis",
        Region = "uk",
        CommenceTimeFrom = "2026-09-17T12:00:00Z",
        CommenceTimeTo = "2026-09-17T23:59:59Z",
    });
    // TODO: Handle 'response' of type V2EventsResponseListEvents
}
catch (ApiException<ListEventsError> ex)
{
    if (ex.Error.TryGetError429(out var error))
    {
        // TODO: Handle 'error' of type Error429
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEventsRequest](src/Oddsrelay/Requests/Discovery/ListEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V2EventsResponseListEvents](src/Oddsrelay/Models/AnyOf/V2EventsResponseListEvents.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[ListEventsError](src/Oddsrelay/Errors/ListEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Regions&gt; ListRegions(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The regions your key covers that have live bookmakers here, with each region's exchanges and coverage model. Free.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Discovery.ListRegions();
    // TODO: Handle 'response' of type Regions
}
catch (ApiException<ListRegionsError> ex)
{
    if (ex.Error.TryGetError429(out var error))
    {
        // TODO: Handle 'error' of type Error429
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Regions](src/Oddsrelay/Models/Regions.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[ListRegionsError](src/Oddsrelay/Errors/ListRegionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V2SportsResponseListSports&gt; ListSports(ListSportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every competition on the matched boards, grouped, with the market keys seen under each. Free. Paged 250 rows at a time in (group, key) order; a cursor expires 300 s after it was issued. `region` missing means `uk`; discovery is not scoped to your key's regions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Discovery.ListSports(new ListSportsRequest { Region = "uk" });
    // TODO: Handle 'response' of type V2SportsResponseListSports
}
catch (ApiException<ListSportsError> ex)
{
    if (ex.Error.TryGetError429(out var error))
    {
        // TODO: Handle 'error' of type Error429
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSportsRequest](src/Oddsrelay/Requests/Discovery/ListSportsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V2SportsResponseListSports](src/Oddsrelay/Models/AnyOf/V2SportsResponseListSports.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[ListSportsError](src/Oddsrelay/Errors/ListSportsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HistoricalApi

> Source: [HistoricalApi](src/Oddsrelay/Api/HistoricalApi.cs)

<details>
<summary><code>Task&lt;V2HistoricalClosingResponse&gt; GetHistoricalClosing(GetHistoricalClosingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

For every event that started on the UTC day `date` in `sports` — matched against the event's held `sport_key` (the key or its start), as on the snapshot route, and never against `competition_key` or a sport name (`football` selects nothing, `soccer` all of soccer) — (bookmakers and exchanges — `bookmakersOnly=true`: bookmakers alone; BETDAQ never): each bookmaker's each outcome's line on the event's kick-off day (UTC) up to kick-off — when it was first seen that day and its price then (`open_at`, `open_price`: 00:00 if it was already listed; `first_seen` is the same instant), its last state before kick-off (`close_at`, `close_price`), its `high` and `low` and how many times it moved (`moves`) over that day up to kick-off, when it was `last_seen`, and whether it was still on the board after kick-off (`inplay_seen`); `ord` numbers outcomes of one name in one market. Each event names itself as the snapshot does (its held `sport_key`/`sport_title`, a race's `venue` — the proven course on days before the archive recorded one — or a teamless event's `event_name`). Nested as the raw board nests (event > bookmakers > markets > outcomes); paged by event (sport, kick-off, id), at most 50 events a page. A day's closing lines are cut the night after it (the release lag).

**Checks, in this order** (the live feed's own): the per-address shield, the key, the flood cap, a suspended account, a browser key's website, the API version; `region` (uk or one international code; outside the regions your key reads 403 `region_not_in_scope`), `historical` in the key; the parameters (each one this route reads, once) and their values; the instant(s); the venues (400 unknown, 403 outside your plan, 403 `exchange_history_unavailable` for any exchange while exchange history is switched off; `bookmakersOnly=true` beside an exchange filter is 400); your account's scope (403 with `valid`; a sport, market or venue left out is the scope's list); `quote=true`; the price (402).

**Price**: /v2/pricing `regions.uk.historical.closing` (an international `region`: its own `regions..historical.closing`) tokens a page with events; a page with none, a 304 and `quote=true` are free. Free closing: at the owner's setting /v2/pricing `regions.uk.historical.free_closing_days` (N), closing lines from the last N complete UTC days before the archive's newest day cost 0 on this route — off today (N is 0); the closing files keep their price.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HistoricalApi.GetHistoricalClosing(new GetHistoricalClosingRequest
    {
        Date = DateTimeOffset.Parse("2026-10-16T00:00:00Z"),
        Sports = "soccer,tennis",
        Bookmakers = "bet365,william_hill",
        Exchanges = "betfair_exchange",
        Markets = "h2h,over_under",
        Quote = "true",
    });
    // TODO: Handle 'response' of type V2HistoricalClosingResponse
}
catch (ApiException<GetHistoricalClosingError> ex)
{
    if (ex.Error.TryGetError429(out var error))
    {
        // TODO: Handle 'error' of type Error429
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHistoricalClosingRequest](src/Oddsrelay/Requests/HistoricalApi/GetHistoricalClosingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V2HistoricalClosingResponse](src/Oddsrelay/Models/AnyOf/V2HistoricalClosingResponse.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[GetHistoricalClosingError](src/Oddsrelay/Errors/GetHistoricalClosingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V2HistoricalEventsOddsResponse&gt; GetHistoricalEventOdds(GetHistoricalEventOddsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every price change of one event from `from` to `to` (at most 24 hours), bookmakers and exchanges (`bookmakersOnly=true`: bookmakers alone; BETDAQ never), as rows: first the event's prices at `from`, then one row per outcome per board version it changed in, in time order. Ids merged with the event are followed too (`meta.ids`). A recording gap is listed in `meta.gaps`. Fold the rows in order to hold the event's prices at any instant of the window. Pages by `cursor`, at most 5,000 rows a page (a page never splits a board version, so it can hold a few more). THE RELEASE LAG: history is released a UTC day at a time, cut the night after the day; the newest instant served is the archive's newest checkpoint's board version plus one hour, and a later one is 400 `date_out_of_range` with `latest`.

**Checks, in this order** (the live feed's own): the per-address shield, the key, the flood cap, a suspended account, a browser key's website, the API version; `region` (uk or one international code; outside the regions your key reads 403 `region_not_in_scope`), `historical` in the key; the parameters (each one this route reads, once) and their values; the instant(s); the venues (400 unknown, 403 outside your plan, 403 `exchange_history_unavailable` for any exchange while exchange history is switched off; `bookmakersOnly=true` beside an exchange filter is 400); your account's scope (403 with `valid`; a sport, market or venue left out is the scope's list); `quote=true`; the price (402); the event's sport inside your account's scope (403 `sport_not_in_plan`).

**Price**: /v2/pricing `regions.uk.historical.event` (an international `region`: its own `regions..historical.event`) tokens a page with rows; a page with none, a 304 and `quote=true` are free.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HistoricalApi.GetHistoricalEventOdds(new GetHistoricalEventOddsRequest
    {
        Id = "some example string",
        From = DateTimeOffset.Parse("2026-10-16T12:00:00Z"),
        To = DateTimeOffset.Parse("2026-10-16T21:00:00Z"),
        Bookmakers = "bet365,william_hill",
        Exchanges = "betfair_exchange",
        Markets = "h2h,over_under",
        Quote = "true",
    });
    // TODO: Handle 'response' of type V2HistoricalEventsOddsResponse
}
catch (ApiException<GetHistoricalEventOddsError> ex)
{
    if (ex.Error.TryGetError429(out var error))
    {
        // TODO: Handle 'error' of type Error429
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHistoricalEventOddsRequest](src/Oddsrelay/Requests/HistoricalApi/GetHistoricalEventOddsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V2HistoricalEventsOddsResponse](src/Oddsrelay/Models/AnyOf/V2HistoricalEventsOddsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[GetHistoricalEventOddsError](src/Oddsrelay/Errors/GetHistoricalEventOddsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BinaryContent&gt; GetHistoricalFile(GetHistoricalFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The file's bytes, `application/gzip` (a gzip CSV: save it as it comes, do not decompress in transit), with `Content-Disposition: attachment`; every bookmaker and exchange of its sport (BETDAQ never; its listing's `bookmakers_only` says whether it holds bookmakers alone). A day file never changes once cut, so it is sent with a long private cache, `Cache-Control: private, max-age=86400, immutable` (a re-cut changes its `ETag`). A day before 2026-10-15 is 400 `date_out_of_range`; an unknown file 404 `not_found`. A day file holds every bookmaker and market of its sport, so an account whose scope narrows `historical`, or whose plan names a bookmaker list, is 403 `files_need_whole_scope` (contact OddsRelay to arrange files). THE DOWNLOAD CAP: a download is sent at a capped rate, and only so many run at once for an account and in all; one more is 429 `too_many_downloads` with `Retry-After`, answered at once (it never waits): retry after that many seconds.

**Price**: /v2/pricing `regions.uk.historical.file_per_mb` (an international `region`: its own `regions..historical.file_per_mb`) tokens per started 1,000,000 bytes served (the listing's `size`); `quote=true` prices it, free; a 304 is free.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HistoricalApi.GetHistoricalFile(new GetHistoricalFileRequest
    {
        Tier = TierGetHistoricalFile.Closing,
        Sport = "some example string",
        File = "2026-10-16.csv.gz",
        Quote = "true",
    });
    // TODO: Handle 'response' of type BinaryContent
}
catch (ApiException<GetHistoricalFileError> ex)
{
    if (ex.Error.TryGetError429(out var error))
    {
        // TODO: Handle 'error' of type Error429
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHistoricalFileRequest](src/Oddsrelay/Requests/HistoricalApi/GetHistoricalFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>BinaryContent</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[GetHistoricalFileError](src/Oddsrelay/Errors/GetHistoricalFileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V2HistoricalOddsRawResponse&gt; GetHistoricalRaw(GetHistoricalRawRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

`/v2/odds/raw` as it was served at `date`, bookmakers and exchanges (`bookmakersOnly=true`: bookmakers alone; BETDAQ never): the same envelope and the same event objects, cut to `sports` and paged the same way (by kick-off, then id; at most 250 events a page), plus `historical`, `timestamp` (the board version used: the latest at or before `date`), `previous_timestamp`, `next_timestamp` and `complete`. `sport_key`, `sport_title` and `competition_key` are the ones the live feed served the event: its first league and competition, held for the event's life (an event last served before 2026-11-13 12:45 UTC has none held: its league as recorded and `competition_key` null). The `sports` filter selects on `sport_key` (the key or its start) and the sport name (`football`), not on `competition_key` as the live feed's does: to get one competition, ask its league's key and keep the events whose `competition_key` is the competition's — the English Premier League is `sports=soccer_premier_league` (every league named Premier League: 56 events at 2026-11-16T12:00:00Z, the 21 English ones with `competition_key` `soccer_english_premier_league`), or `sports=soccer` for every league its events were first served under. An event last served before 2026-11-13 12:45 UTC has `competition_key` null. A race names its course (`venue`) as the live feed spells it; one recorded before 2026-11-13 12:49 UTC carries it only where the archive proves it (23,035 of 24,262 races 2026-10-15 to 2026-11-12; the rest carry no `venue`). `previous_ids` are the merges known at that instant. Served gzip only. THE RELEASE LAG: history is released a UTC day at a time, cut the night after the day; the newest instant served is the archive's newest checkpoint's board version plus one hour, and a later one is 400 `date_out_of_range` with `latest`.

**Checks, in this order** (the live feed's own): the per-address shield, the key, the flood cap, a suspended account, a browser key's website, the API version; `region` (uk or one international code; outside the regions your key reads 403 `region_not_in_scope`), `historical` in the key; the parameters (each one this route reads, once) and their values; the instant(s); the venues (400 unknown, 403 outside your plan, 403 `exchange_history_unavailable` for any exchange while exchange history is switched off; `bookmakersOnly=true` beside an exchange filter is 400); your account's scope (403 with `valid`; a sport, market or venue left out is the scope's list); `quote=true`; the price (402).

**Price**: /v2/pricing `regions.uk.historical.snapshot` (an international `region`: its own `regions..historical.snapshot`) tokens a page with events; a page with none, a 304 and `quote=true` are free.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HistoricalApi.GetHistoricalRaw(new GetHistoricalRawRequest
    {
        Date = DateTimeOffset.Parse("2026-10-16T19:45:00Z"),
        Sports = "soccer,tennis",
        Bookmakers = "bet365,william_hill",
        Exchanges = "betfair_exchange",
        Markets = "h2h,over_under",
        Quote = "true",
        AcceptEncoding = "gzip",
    });
    // TODO: Handle 'response' of type V2HistoricalOddsRawResponse
}
catch (ApiException<GetHistoricalRawError> ex)
{
    if (ex.Error.TryGetError429(out var error))
    {
        // TODO: Handle 'error' of type Error429
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHistoricalRawRequest](src/Oddsrelay/Requests/HistoricalApi/GetHistoricalRawRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V2HistoricalOddsRawResponse](src/Oddsrelay/Models/AnyOf/V2HistoricalOddsRawResponse.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[GetHistoricalRawError](src/Oddsrelay/Errors/GetHistoricalRawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FilesEnvelope&gt; ListHistoricalFiles(ListHistoricalFilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Betfair's model: the archive cut into one gzip CSV per tier, sport and UTC day, every bookmaker and exchange (BETDAQ never; each file's `bookmakers_only` says whether it holds bookmakers alone) — `closing` (the closing lines), `60s` (the board as it stood at each whole minute) and `changes` (every price change), cut the night after the day (the release lag); `5s` and `1s` (the board as it stood at each 5-second mark or at each second) are cut by arrangement and listed only where a file exists. Each CSV row names its event's `venue` (a race's course) and `event_name` (a teamless event's name) in two columns after `op` (`changes`, `60s`, `5s`, `1s`) or `inplay_seen` (`closing`), empty when the event has neither, from 2026-11-13 (event identity); on 2026-11-13 itself a race carries its course only where it was recorded (from 12:49 UTC, and not on a card listed earlier whose prices did not move after), and no day before carries the columns: an archived file is never rewritten, and the JSON routes (snapshot, event history, closing) serve every course the archive proves for those days. An `in_play` column, where present, stays last. Lists each file with its size and its price; download it from its `url`. Free. A day file holds every bookmaker and market of its sport, so an account whose scope narrows `historical`, or whose plan names a bookmaker list, is 403 `files_need_whole_scope` (contact OddsRelay to arrange files).

**Checks, in this order** (the live feed's own): the per-address shield, the key, the flood cap, a suspended account, a browser key's website, the API version; `region` (uk or one international code; outside the regions your key reads 403 `region_not_in_scope`), `historical` in the key; the parameters (each one this route reads, once); your account's scope or your plan's bookmaker list narrowing it (403 `files_need_whole_scope`); `tier`, then `from` and `to`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HistoricalApi.ListHistoricalFiles(new ListHistoricalFilesRequest { Sports = "soccer" });
    // TODO: Handle 'response' of type FilesEnvelope
}
catch (ApiException<ListHistoricalFilesError> ex)
{
    if (ex.Error.TryGetError429(out var error))
    {
        // TODO: Handle 'error' of type Error429
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListHistoricalFilesRequest](src/Oddsrelay/Requests/HistoricalApi/ListHistoricalFilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FilesEnvelope](src/Oddsrelay/Models/FilesEnvelope.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[ListHistoricalFilesError](src/Oddsrelay/Errors/ListHistoricalFilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Odds

> Source: [Odds](src/Oddsrelay/Api/Odds.cs)

<details>
<summary><code>Task&lt;V2OddsResponse&gt; GetMatchedBoard(GetMatchedBoardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The six matched boards: each event's bookmaker back prices beside the exchanges' lay prices (`dutching`: back legs that cover every outcome, grouped by `dutch_id`; `each-way` and `extra-place`: each-way terms against win and place lays).

**Checks, in this order** (each refusal is free): the per-address shield, the key, the account's flood cap, a suspended account, a browser key's website, the API version; then `type` (404 `unknown_type`), `region`, the region in the key (403 `region_not_in_scope`), the product in the key (403 `not_in_key_scope`), the product in the region (403 `product_not_in_region`: a region with no exchange serves only dutching and raw); then the parameters: each one this route reads, once; `format`, `oddsFormat` and `dateFormat` values; on `standard` and `dutching` decimal ISO only and gzip accepted (400 `add Accept-Encoding: gzip; with curl use --compressed`); then the filters (400 unknown values, 403 `bookmaker_not_in_region`, then your account's scope: 403 `sport_not_in_plan`, `market_not_in_plan`, `bookmaker_not_in_plan`, `exchange_not_in_plan`; and your plan's bookmaker list), then `quote=true`, the price (402), and the board (503 while it is not ready).

**Filters** cut the whole board's events in order: sport and kick-off, then markets, then back offers by bookmaker and lay offers by exchange; an outcome left with no back or no lay goes, then empty markets and events. `dutching` keeps a dutch only when every leg is a named venue. A filtered reply is priced on its filters (`/v2/pricing`); the kick-off window is never priced.

**Freshness**: `meta.processed_at` and `X-Processed-At` are the board time; `meta.last_seen` is each venue and sport's last read. The API drops no row for age; a venue not read within its own window (at most two minutes) is off the board until its next read.

**Conditional requests**: send the `ETag` back as `If-None-Match`; an unchanged body is a 304 with no body, free. A reply with no events is free.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Odds.GetMatchedBoard(new GetMatchedBoardRequest
    {
        Type = Type2GetMatchedBoard.Standard,
        Region = "uk",
        Quote = "true",
        Sports = "tennis",
        Bookmakers = "william_hill",
        Exchanges = "betfair_exchange",
        Markets = "h2h",
        CommenceTimeFrom = "2026-09-17T12:00:00Z",
        CommenceTimeTo = "2026-09-17T23:59:59Z",
        AcceptEncoding = "gzip",
    });
    // TODO: Handle 'response' of type V2OddsResponse
}
catch (ApiException<GetMatchedBoardError> ex)
{
    if (ex.Error.TryGetError429(out var error))
    {
        // TODO: Handle 'error' of type Error429
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMatchedBoardRequest](src/Oddsrelay/Requests/Odds/GetMatchedBoardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V2OddsResponse](src/Oddsrelay/Models/AnyOf/V2OddsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[GetMatchedBoardError](src/Oddsrelay/Errors/GetMatchedBoardError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V2OddsRawResponse&gt; GetRawBoard(GetRawBoardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every venue's prices per event, one page at a time: bookmakers as `{name, price}`, exchanges quoting a lay side as `{name, back_price, lay_price, available}`. Served gzip only: a request refusing gzip is 400 `add Accept-Encoding: gzip; with curl use --compressed`.

**Checks, in this order**: the per-address shield, the key, the flood cap, a suspended account, a browser key's website, the API version; `region`, the region and `raw` in the key; the parameters (each one this route reads, once) and their values; the filters (400 unknown values, 403 `bookmaker_not_in_region`, 403 `bookmaker_not_in_plan`, then your account's scope: 403 `sport_not_in_plan`, `market_not_in_plan`, `bookmaker_not_in_plan`); `includeLinks` and `includeLiquidity`; `limit`; `cursor`; gzip; the raw board (503 `raw_not_enabled`); the page (503 while it cannot be cut); `quote=true`; the price (402).

**Paging**: pages are ordered by (kick-off, event id) and a cursor resumes strictly after the last event it saw, so an event that leaves the board between pages never restarts the walk. The accepted limit: an event whose kick-off moves across the cursor during a walk can appear twice or be missed. Dedupe by event `id`, and take a missed event on the next walk. A cursor expires 300 s after it was issued.

**Following changes**: walk with `updatedSince` set to the start of your previous walk; `last_update` is when a venue's market last moved (see the schema for what it is not).

**Price**: a page pays its share of the query's price (its prices over all the query's events' prices, at least 1; `eventIds` and `requireBookmakers` narrow the page, never the query), so a whole walk pays the query's price (narrowed by `eventIds` or `requireBookmakers`, only its kept events' share of it); a recent `updatedSince` pays a reduced share. `quote=true` prices this page.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Odds.GetRawBoard(new GetRawBoardRequest
    {
        Region = "uk",
        Sports = "tennis",
        Bookmakers = "betfair_exchange",
        RequireBookmakers = "sky_bet,paddy_power,william_hill,ladbrokes,betfred,bet365",
        Markets = "h2h",
        CommenceTimeFrom = "2026-09-17T12:00:00Z",
        CommenceTimeTo = "2026-09-17T23:59:59Z",
        UpdatedSince = "2026-09-17T02:20:00Z",
        Quote = "true",
        AcceptEncoding = "gzip",
    });
    // TODO: Handle 'response' of type V2OddsRawResponse
}
catch (ApiException<GetRawBoardError> ex)
{
    if (ex.Error.TryGetError429(out var error))
    {
        // TODO: Handle 'error' of type Error429
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRawBoardRequest](src/Oddsrelay/Requests/Odds/GetRawBoardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V2OddsRawResponse](src/Oddsrelay/Models/AnyOf/V2OddsRawResponse.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[GetRawBoardError](src/Oddsrelay/Errors/GetRawBoardError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V2OddsEventResponse&gt; GetRawEvent(GetRawEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

One raw event by id, every venue (a plan with a bookmaker list sees those venues and the region's exchanges; an account scope sees its raw venue list and markets only, no exchange added). Checks: the key and scope as raw, the parameters and their values, the raw board (503 `raw_not_enabled`), the id (404 `unknown_event`), the event's sport in your account's raw scope (403 `sport_not_in_plan`), `quote=true`, the price (402). The price is the whole event's, whatever the scope cuts. Priced by the event's share of the region's raw prices. Gzip unless refused (over 1 kB).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Odds.GetRawEvent(new GetRawEventRequest
    {
        Id = "or_evt_da71d5873e85",
        Region = "uk",
        Quote = "true",
    });
    // TODO: Handle 'response' of type V2OddsEventResponse
}
catch (ApiException<GetRawEventError> ex)
{
    if (ex.Error.TryGetError429(out var error))
    {
        // TODO: Handle 'error' of type Error429
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRawEventRequest](src/Oddsrelay/Requests/Odds/GetRawEventRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V2OddsEventResponse](src/Oddsrelay/Models/AnyOf/V2OddsEventResponse.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[GetRawEventError](src/Oddsrelay/Errors/GetRawEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Service

> Source: [Service](src/Oddsrelay/Api/Service.cs)

<details>
<summary><code>Task&lt;V2CoverageResponse&gt; GetCoverage(GetCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

One document per region, in two views. **Keyless** (no `Authorization` and no `x-api-key` header): per product, each (venue, sport) `live` or `interrupted_24h`, no counts and no times, then `markets`: per product, the market keys it carries, each one a value its `markets` filter takes now; the per-address shield only; `Cache-Control: public, max-age=60` and `Vary: Authorization, X-Api-Key, Accept-Encoding` on a 200; `Access-Control-Allow-Origin: *` on every reply, refusals and errors included. **Keyed** (either header present, even empty: an invalid key is 401): your key's products the region serves, venues with rows now, their `events` and `last_seen`; on an account with a scope, only its products and, per product, the venues and sports it admits (markets are not applied: the document has no market grain; a scope that cannot be applied is 503 `temporarily_unavailable`); free; the flood cap applies. Both: `region` missing means `uk`, gzip over 1 kB unless refused, 503 until the first document is built.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Service.GetCoverage(new GetCoverageRequest { Region = "uk" });
    // TODO: Handle 'response' of type V2CoverageResponse
}
catch (ApiException<GetCoverageError> ex)
{
    if (ex.Error.TryGetError400(out var error))
    {
        // TODO: Handle 'error' of type Error400
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCoverageRequest](src/Oddsrelay/Requests/Service/GetCoverageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V2CoverageResponse](src/Oddsrelay/Models/AnyOf/V2CoverageResponse.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[GetCoverageError](src/Oddsrelay/Errors/GetCoverageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Health&gt; GetHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Each board's `processed_at`, odds age (`age_s`) and event `count`, and a verdict: `degraded` when a board is past the age bound or cannot be served. Always HTTP 200 whatever the verdict. Free. Plain JSON.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Service.GetHealth();
    // TODO: Handle 'response' of type Health
}
catch (ApiException<GetHealthError> ex)
{
    if (ex.Error.TryGetError400(out var error))
    {
        // TODO: Handle 'error' of type Error400
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Health](src/Oddsrelay/Models/Health.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[GetHealthError](src/Oddsrelay/Errors/GetHealthError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; GetLiveness(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Is the service up. KEYLESS and before every other check. `text/plain`, `Cache-Control: no-store`: the first line is `ok` (200) or `warming` (503), then how many boards can be served and any that cannot. Liveness only: board freshness is `/v2/health` and `/v2/status`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Service.GetLiveness();
    // TODO: Handle 'response' of type string
}
catch (ApiException<GetLivenessError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[GetLivenessError](src/Oddsrelay/Errors/GetLivenessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetOpenApi(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This OpenAPI document. KEYLESS: the per-address shield only, a key header is ignored, no token is spent. `ETag` is its SHA-256 (`-gz` on the gzip copy); 304 on a match; gzip unless refused; `Cache-Control: public, max-age=300`; `Access-Control-Allow-Origin: *` on every reply, refusals and errors included. Takes no parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Service.GetOpenApi();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetOpenApiError> ex)
{
    if (ex.Error.TryGetError400(out var error))
    {
        // TODO: Handle 'error' of type Error400
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[GetOpenApiError](src/Oddsrelay/Errors/GetOpenApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Spotlight&gt; GetSpotlight(GetSpotlightRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

THE OddsRelay HOME PAGE'S DISPLAY ROUTE, NOT FOR INTEGRATION: build on the matched boards. One live football arbitrage and five back/lay pairs, worked out from the `dutching` and `standard` boards. Each arb leg, and each pair's `back` and `lay`, carries `link`: that venue's page for the event as the board carries it, https only, left out where the board has none; no other field holds a link. `arb`: football `h2h` only, kick-off at least 10 minutes away, one dutch's back legs covering the home team, `Draw` and the away team once each at three different bookmakers, rated 100 lay, at most 125 % and still winning after the exchange's commission (5 % on `betfair_exchange`, 2 % on any other: back × (1 − c) > lay − c), else that outcome shows none; at most one per event, the five with the highest 100 × back ÷ lay, best first; [] when none passes. `selection` is the outcome's name with its line when the name lacks it (`Over 2.5`); a racing pair carries `venue` in place of the teams. `generated_at` is the older board's `processed_at`: the data's age (the reply's own time when no board is held). While boards warm it answers `arb` null and `pairs` [] in a 200. KEYLESS: the per-address shield only, a key header is ignored, no token is spent. `Cache-Control: public, max-age=10`; `ETag` the content label, 304 on a match; `Access-Control-Allow-Origin: *` on every reply, refusals and errors included. Plain JSON (never gzip).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Service.GetSpotlight(new GetSpotlightRequest { Region = "uk" });
    // TODO: Handle 'response' of type Spotlight
}
catch (ApiException<GetSpotlightError> ex)
{
    if (ex.Error.TryGetV2Spotlight400ErrorGetSpotlight(out var error))
    {
        // TODO: Handle 'error' of type V2Spotlight400ErrorGetSpotlight
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSpotlightRequest](src/Oddsrelay/Requests/Service/GetSpotlightRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Spotlight](src/Oddsrelay/Models/Spotlight.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[GetSpotlightError](src/Oddsrelay/Errors/GetSpotlightError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Status2&gt; GetStatus(GetStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Per product the region serves: `ok`, `slow` or `stale`, judged on each board's odds age (not servable or not held is `stale`). While boards warm every product reads `stale` in a 200. KEYLESS: the per-address shield only, a key header is ignored, no token is spent. `Cache-Control: public, max-age=10` on a 200; `Access-Control-Allow-Origin: *` on every reply, refusals and errors included. Plain JSON (never gzip).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Service.GetStatus(new GetStatusRequest { Region = "uk" });
    // TODO: Handle 'response' of type Status2
}
catch (ApiException<GetStatusError> ex)
{
    if (ex.Error.TryGetError400(out var error))
    {
        // TODO: Handle 'error' of type Error400
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStatusRequest](src/Oddsrelay/Requests/Service/GetStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Status2](src/Oddsrelay/Models/Status2.cs)</code>

**OnError**: <code>[ApiException](src/Oddsrelay/Core/Exceptions/ApiException.cs)&lt;[GetStatusError](src/Oddsrelay/Errors/GetStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

