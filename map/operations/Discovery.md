<!-- Generated file — do not edit; regenerated with the SDK. -->

# Discovery — operations

Accessor: `client.Discovery` · Source: `src/Oddsrelay/Api/Discovery.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### EventChanges

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `EventChanges(EventChangesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Since`
- **Query params (wire ← C#)**: `since` ← `Since`, `region` ← `Region`, `sports` ← `Sports`, `leagues` ← `Leagues`, `eventIds` ← `EventIds`, `commenceTimeFrom` ← `CommenceTimeFrom`, `commenceTimeTo` ← `CommenceTimeTo`, `limit` ← `Limit`, `dateFormat` ← `DateFormat`
- **Returns**: `V2EventsChangesResponse`
- **Error**: `ApiException<EventChangesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError4032([NotNullWhen(true)] out Error4032? value)` [400, 403] · `TryGetError503([NotNullWhen(true)] out Error503? value)` [401] · `TryGetError4002([NotNullWhen(true)] out Error4002? value)` [404] · `TryGetError410([NotNullWhen(true)] out Error410? value)` [410] · `TryGetError4292([NotNullWhen(true)] out Error4292? value)` [429] · `TryGetError400([NotNullWhen(true)] out Error400? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError403([NotNullWhen(true)] out Error403? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EventChangesRequest` | `src/Oddsrelay/Requests/Discovery/EventChangesRequest.cs` |
| `DateFormatVariantKwnvlu` | `src/Oddsrelay/Models/Enums/DateFormatVariantKwnvlu.cs` |
| `V2EventsChangesResponse` | `src/Oddsrelay/Models/V2EventsChangesResponse.cs` |
| `EventChangesError` | `src/Oddsrelay/Errors/EventChangesError.cs` |
| `Error4032` | `src/Oddsrelay/Models/Error4032.cs` |
| `Error503` | `src/Oddsrelay/Models/Error503.cs` |
| `Error4002` | `src/Oddsrelay/Models/Error4002.cs` |
| `Error410` | `src/Oddsrelay/Models/Error410.cs` |
| `Error4292` | `src/Oddsrelay/Models/Error4292.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error403` | `src/Oddsrelay/Models/Error403.cs` |

### EventStates

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `EventStates(EventStatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `region` ← `Region`, `sports` ← `Sports`, `leagues` ← `Leagues`, `eventIds` ← `EventIds`, `states` ← `States`, `commenceTimeFrom` ← `CommenceTimeFrom`, `commenceTimeTo` ← `CommenceTimeTo`, `limit` ← `Limit`, `cursor` ← `Cursor`, `dateFormat` ← `DateFormat`
- **Returns**: `V2EventsStateResponse`
- **Error**: `ApiException<EventStatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError4032([NotNullWhen(true)] out Error4032? value)` [400, 403] · `TryGetError503([NotNullWhen(true)] out Error503? value)` [401] · `TryGetError4002([NotNullWhen(true)] out Error4002? value)` [404] · `TryGetError4292([NotNullWhen(true)] out Error4292? value)` [429] · `TryGetError400([NotNullWhen(true)] out Error400? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError403([NotNullWhen(true)] out Error403? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EventStatesRequest` | `src/Oddsrelay/Requests/Discovery/EventStatesRequest.cs` |
| `DateFormatVariantKwnvlu` | `src/Oddsrelay/Models/Enums/DateFormatVariantKwnvlu.cs` |
| `V2EventsStateResponse` | `src/Oddsrelay/Models/V2EventsStateResponse.cs` |
| `EventStatesError` | `src/Oddsrelay/Errors/EventStatesError.cs` |
| `Error4032` | `src/Oddsrelay/Models/Error4032.cs` |
| `Error503` | `src/Oddsrelay/Models/Error503.cs` |
| `Error4002` | `src/Oddsrelay/Models/Error4002.cs` |
| `Error4292` | `src/Oddsrelay/Models/Error4292.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error403` | `src/Oddsrelay/Models/Error403.cs` |

### ListBookmakers

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `ListBookmakers(ListBookmakersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `V2BookmakersResponseListBookmakers`
- **Error**: `ApiException<ListBookmakersError>` — **Case A (typed)**
- **Error accessors**: `TryGetError429([NotNullWhen(true)] out Error429? value)` [400] · `TryGetError503([NotNullWhen(true)] out Error503? value)` [401] · `TryGetError4292([NotNullWhen(true)] out Error4292? value)` [403] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [429] · `TryGetError400([NotNullWhen(true)] out Error400? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError403([NotNullWhen(true)] out Error403? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBookmakersRequest` | `src/Oddsrelay/Requests/Discovery/ListBookmakersRequest.cs` |
| `FormatVariantXdiqbb` | `src/Oddsrelay/Models/Enums/FormatVariantXdiqbb.cs` |
| `V2BookmakersResponseListBookmakers` | `src/Oddsrelay/Models/AnyOf/V2BookmakersResponseListBookmakers.cs` |
| `ListBookmakersError` | `src/Oddsrelay/Errors/ListBookmakersError.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error503` | `src/Oddsrelay/Models/Error503.cs` |
| `Error4292` | `src/Oddsrelay/Models/Error4292.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error403` | `src/Oddsrelay/Models/Error403.cs` |

### ListEvents

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `ListEvents(ListEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sport`
- **Query params (wire ← C#)**: `sport` ← `Sport`, `region` ← `Region`, `format` ← `Format`, `dateFormat` ← `DateFormat`, `cursor` ← `Cursor`, `eventIds` ← `EventIds`, `commenceTimeFrom` ← `CommenceTimeFrom`, `commenceTimeTo` ← `CommenceTimeTo`
- **Returns**: `V2EventsResponseListEvents`
- **Error**: `ApiException<ListEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError429([NotNullWhen(true)] out Error429? value)` [400] · `TryGetError503([NotNullWhen(true)] out Error503? value)` [401] · `TryGetError4292([NotNullWhen(true)] out Error4292? value)` [403] · `TryGetV2Events404ErrorListEvents([NotNullWhen(true)] out V2Events404ErrorListEvents? value)` [404] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [429] · `TryGetError400([NotNullWhen(true)] out Error400? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError403([NotNullWhen(true)] out Error403? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEventsRequest` | `src/Oddsrelay/Requests/Discovery/ListEventsRequest.cs` |
| `FormatVariantXdiqbb` | `src/Oddsrelay/Models/Enums/FormatVariantXdiqbb.cs` |
| `DateFormatVariantYtqjes` | `src/Oddsrelay/Models/Enums/DateFormatVariantYtqjes.cs` |
| `V2EventsResponseListEvents` | `src/Oddsrelay/Models/AnyOf/V2EventsResponseListEvents.cs` |
| `ListEventsError` | `src/Oddsrelay/Errors/ListEventsError.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error503` | `src/Oddsrelay/Models/Error503.cs` |
| `Error4292` | `src/Oddsrelay/Models/Error4292.cs` |
| `V2Events404ErrorListEvents` | `src/Oddsrelay/Models/V2Events404ErrorListEvents.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error403` | `src/Oddsrelay/Models/Error403.cs` |

### ListRegions

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `ListRegions(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Regions`
- **Error**: `ApiException<ListRegionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError429([NotNullWhen(true)] out Error429? value)` [400] · `TryGetError503([NotNullWhen(true)] out Error503? value)` [401] · `TryGetError4292([NotNullWhen(true)] out Error4292? value)` [403] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [429] · `TryGetError400([NotNullWhen(true)] out Error400? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError403([NotNullWhen(true)] out Error403? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Regions` | `src/Oddsrelay/Models/Regions.cs` |
| `ListRegionsError` | `src/Oddsrelay/Errors/ListRegionsError.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error503` | `src/Oddsrelay/Models/Error503.cs` |
| `Error4292` | `src/Oddsrelay/Models/Error4292.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error403` | `src/Oddsrelay/Models/Error403.cs` |

### ListSports

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `ListSports(ListSportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `region` ← `Region`, `format` ← `Format`, `dateFormat` ← `DateFormat`, `cursor` ← `Cursor`
- **Returns**: `V2SportsResponseListSports`
- **Error**: `ApiException<ListSportsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError429([NotNullWhen(true)] out Error429? value)` [400] · `TryGetError503([NotNullWhen(true)] out Error503? value)` [401] · `TryGetError4292([NotNullWhen(true)] out Error4292? value)` [403] · `TryGetV2Sports404ErrorListSports([NotNullWhen(true)] out V2Sports404ErrorListSports? value)` [404] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [429] · `TryGetError400([NotNullWhen(true)] out Error400? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError403([NotNullWhen(true)] out Error403? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSportsRequest` | `src/Oddsrelay/Requests/Discovery/ListSportsRequest.cs` |
| `FormatVariantXdiqbb` | `src/Oddsrelay/Models/Enums/FormatVariantXdiqbb.cs` |
| `DateFormatVariantYtqjes` | `src/Oddsrelay/Models/Enums/DateFormatVariantYtqjes.cs` |
| `V2SportsResponseListSports` | `src/Oddsrelay/Models/AnyOf/V2SportsResponseListSports.cs` |
| `ListSportsError` | `src/Oddsrelay/Errors/ListSportsError.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error503` | `src/Oddsrelay/Models/Error503.cs` |
| `Error4292` | `src/Oddsrelay/Models/Error4292.cs` |
| `V2Sports404ErrorListSports` | `src/Oddsrelay/Models/V2Sports404ErrorListSports.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error403` | `src/Oddsrelay/Models/Error403.cs` |

