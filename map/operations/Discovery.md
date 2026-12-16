<!-- Generated file — do not edit; regenerated with the SDK. -->

# Discovery — operations

Accessor: `client.Discovery` · Source: `src/Oddsrelay/Api/Discovery.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListBookmakers

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `ListBookmakers(ListBookmakersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `V2BookmakersResponseListBookmakers`
- **Result**: `Task<ApiResult<V2BookmakersResponseListBookmakers, ListBookmakersError>> ListBookmakersAsResult(ListBookmakersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBookmakersError>` — **Case A (typed)**
- **Error accessors**: `TryGetError400([NotNullWhen(true)] out Error400? value)` [400] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [401] · `TryGetError403OddsRelayDiscoveryApi([NotNullWhen(true)] out Error403OddsRelayDiscoveryApi? value)` [403] · `TryGetError429OddsRelayDiscoveryApi([NotNullWhen(true)] out Error429OddsRelayDiscoveryApi? value)` [429] · `TryGetError500([NotNullWhen(true)] out Error500? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError503OddsRelayDiscoveryApi([NotNullWhen(true)] out Error503OddsRelayDiscoveryApi? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBookmakersRequest` | `src/Oddsrelay/Requests/Discovery/ListBookmakersRequest.cs` |
| `Format` | `src/Oddsrelay/Models/Enums/Format.cs` |
| `V2BookmakersResponseListBookmakers` | `src/Oddsrelay/Models/AnyOf/V2BookmakersResponseListBookmakers.cs` |
| `ListBookmakersError` | `src/Oddsrelay/Errors/ListBookmakersError.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error403OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error403OddsRelayDiscoveryApi.cs` |
| `Error429OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error429OddsRelayDiscoveryApi.cs` |
| `Error500` | `src/Oddsrelay/Models/Error500.cs` |
| `Error503OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error503OddsRelayDiscoveryApi.cs` |

### ListEvents

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `ListEvents(ListEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sport`
- **Query params (wire ← C#)**: `sport` ← `Sport`, `region` ← `Region`, `format` ← `Format`, `dateFormat` ← `DateFormat`, `cursor` ← `Cursor`, `eventIds` ← `EventIds`, `commenceTimeFrom` ← `CommenceTimeFrom`, `commenceTimeTo` ← `CommenceTimeTo`
- **Returns**: `V2EventsResponseListEvents`
- **Result**: `Task<ApiResult<V2EventsResponseListEvents, ListEventsError>> ListEventsAsResult(ListEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError400([NotNullWhen(true)] out Error400? value)` [400] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [401] · `TryGetError403OddsRelayDiscoveryApi([NotNullWhen(true)] out Error403OddsRelayDiscoveryApi? value)` [403] · `TryGetError404([NotNullWhen(true)] out Error404? value)` [404] · `TryGetError429OddsRelayDiscoveryApi([NotNullWhen(true)] out Error429OddsRelayDiscoveryApi? value)` [429] · `TryGetError500([NotNullWhen(true)] out Error500? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError503OddsRelayDiscoveryApi([NotNullWhen(true)] out Error503OddsRelayDiscoveryApi? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEventsRequest` | `src/Oddsrelay/Requests/Discovery/ListEventsRequest.cs` |
| `Format` | `src/Oddsrelay/Models/Enums/Format.cs` |
| `DateFormat` | `src/Oddsrelay/Models/Enums/DateFormat.cs` |
| `V2EventsResponseListEvents` | `src/Oddsrelay/Models/AnyOf/V2EventsResponseListEvents.cs` |
| `ListEventsError` | `src/Oddsrelay/Errors/ListEventsError.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error403OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error403OddsRelayDiscoveryApi.cs` |
| `Error404` | `src/Oddsrelay/Models/Error404.cs` |
| `Error429OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error429OddsRelayDiscoveryApi.cs` |
| `Error500` | `src/Oddsrelay/Models/Error500.cs` |
| `Error503OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error503OddsRelayDiscoveryApi.cs` |

### ListRegions

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `ListRegions(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Regions`
- **Result**: `Task<ApiResult<Regions, ListRegionsError>> ListRegionsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRegionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError400([NotNullWhen(true)] out Error400? value)` [400] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [401] · `TryGetError403OddsRelayDiscoveryApi([NotNullWhen(true)] out Error403OddsRelayDiscoveryApi? value)` [403] · `TryGetError429OddsRelayDiscoveryApi([NotNullWhen(true)] out Error429OddsRelayDiscoveryApi? value)` [429] · `TryGetError500([NotNullWhen(true)] out Error500? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError503OddsRelayDiscoveryApi([NotNullWhen(true)] out Error503OddsRelayDiscoveryApi? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Regions` | `src/Oddsrelay/Models/Regions.cs` |
| `ListRegionsError` | `src/Oddsrelay/Errors/ListRegionsError.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error403OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error403OddsRelayDiscoveryApi.cs` |
| `Error429OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error429OddsRelayDiscoveryApi.cs` |
| `Error500` | `src/Oddsrelay/Models/Error500.cs` |
| `Error503OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error503OddsRelayDiscoveryApi.cs` |

### ListSports

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `ListSports(ListSportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `region` ← `Region`, `format` ← `Format`, `dateFormat` ← `DateFormat`, `cursor` ← `Cursor`
- **Returns**: `V2SportsResponseListSports`
- **Result**: `Task<ApiResult<V2SportsResponseListSports, ListSportsError>> ListSportsAsResult(ListSportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSportsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError400([NotNullWhen(true)] out Error400? value)` [400] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [401] · `TryGetError403OddsRelayDiscoveryApi([NotNullWhen(true)] out Error403OddsRelayDiscoveryApi? value)` [403] · `TryGetError404([NotNullWhen(true)] out Error404? value)` [404] · `TryGetError429OddsRelayDiscoveryApi([NotNullWhen(true)] out Error429OddsRelayDiscoveryApi? value)` [429] · `TryGetError500([NotNullWhen(true)] out Error500? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError503OddsRelayDiscoveryApi([NotNullWhen(true)] out Error503OddsRelayDiscoveryApi? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSportsRequest` | `src/Oddsrelay/Requests/Discovery/ListSportsRequest.cs` |
| `Format` | `src/Oddsrelay/Models/Enums/Format.cs` |
| `DateFormat` | `src/Oddsrelay/Models/Enums/DateFormat.cs` |
| `V2SportsResponseListSports` | `src/Oddsrelay/Models/AnyOf/V2SportsResponseListSports.cs` |
| `ListSportsError` | `src/Oddsrelay/Errors/ListSportsError.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error403OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error403OddsRelayDiscoveryApi.cs` |
| `Error404` | `src/Oddsrelay/Models/Error404.cs` |
| `Error429OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error429OddsRelayDiscoveryApi.cs` |
| `Error500` | `src/Oddsrelay/Models/Error500.cs` |
| `Error503OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error503OddsRelayDiscoveryApi.cs` |

