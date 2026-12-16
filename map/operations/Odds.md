<!-- Generated file — do not edit; regenerated with the SDK. -->

# Odds — operations

Accessor: `client.Odds` · Source: `src/Oddsrelay/Api/Odds.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetMatchedBoard

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `GetMatchedBoard(GetMatchedBoardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Type`, `AcceptEncoding`
- **Query params (wire ← C#)**: `region` ← `Region`, `format` ← `Format`, `oddsFormat` ← `OddsFormat`, `dateFormat` ← `DateFormat`, `quote` ← `Quote`, `sports` ← `Sports`, `bookmakers` ← `Bookmakers`, `exchanges` ← `Exchanges`, `markets` ← `Markets`, `commenceTimeFrom` ← `CommenceTimeFrom`, `commenceTimeTo` ← `CommenceTimeTo`
- **Returns**: `V2OddsResponse`
- **Result**: `Task<ApiResult<V2OddsResponse, GetMatchedBoardError>> GetMatchedBoardAsResult(GetMatchedBoardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMatchedBoardError>` — **Case A (typed)**
- **Error accessors**: `TryGetError400([NotNullWhen(true)] out Error400? value)` [400] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [401] · `TryGetError402([NotNullWhen(true)] out Error402? value)` [402] · `TryGetError403OddsRelayDiscoveryApi([NotNullWhen(true)] out Error403OddsRelayDiscoveryApi? value)` [403] · `TryGetError404([NotNullWhen(true)] out Error404? value)` [404] · `TryGetError429OddsRelayDiscoveryApi([NotNullWhen(true)] out Error429OddsRelayDiscoveryApi? value)` [429] · `TryGetError500([NotNullWhen(true)] out Error500? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError503OddsRelayDiscoveryApi([NotNullWhen(true)] out Error503OddsRelayDiscoveryApi? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMatchedBoardRequest` | `src/Oddsrelay/Requests/Odds/GetMatchedBoardRequest.cs` |
| `TypeGetMatchedBoard` | `src/Oddsrelay/Models/Enums/TypeGetMatchedBoard.cs` |
| `Format` | `src/Oddsrelay/Models/Enums/Format.cs` |
| `OddsFormat` | `src/Oddsrelay/Models/Enums/OddsFormat.cs` |
| `DateFormat` | `src/Oddsrelay/Models/Enums/DateFormat.cs` |
| `V2OddsResponse` | `src/Oddsrelay/Models/AnyOf/V2OddsResponse.cs` |
| `GetMatchedBoardError` | `src/Oddsrelay/Errors/GetMatchedBoardError.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error402` | `src/Oddsrelay/Models/Error402.cs` |
| `Error403OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error403OddsRelayDiscoveryApi.cs` |
| `Error404` | `src/Oddsrelay/Models/Error404.cs` |
| `Error429OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error429OddsRelayDiscoveryApi.cs` |
| `Error500` | `src/Oddsrelay/Models/Error500.cs` |
| `Error503OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error503OddsRelayDiscoveryApi.cs` |

### GetRawBoard

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `GetRawBoard(GetRawBoardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AcceptEncoding`
- **Query params (wire ← C#)**: `region` ← `Region`, `format` ← `Format`, `oddsFormat` ← `OddsFormat`, `dateFormat` ← `DateFormat`, `sports` ← `Sports`, `sport` ← `Sport`, `leagues` ← `Leagues`, `bookmakers` ← `Bookmakers`, `requireBookmakers` ← `RequireBookmakers`, `markets` ← `Markets`, `eventIds` ← `EventIds`, `commenceTimeFrom` ← `CommenceTimeFrom`, `commenceTimeTo` ← `CommenceTimeTo`, `updatedSince` ← `UpdatedSince`, `exchangesOnly` ← `ExchangesOnly`, `includeLinks` ← `IncludeLinks`, `includeLiquidity` ← `IncludeLiquidity`, `cursor` ← `Cursor`, `limit` ← `Limit`, `quote` ← `Quote`
- **Returns**: `V2OddsRawResponse`
- **Result**: `Task<ApiResult<V2OddsRawResponse, GetRawBoardError>> GetRawBoardAsResult(GetRawBoardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRawBoardError>` — **Case A (typed)**
- **Error accessors**: `TryGetError400([NotNullWhen(true)] out Error400? value)` [400] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [401] · `TryGetError402([NotNullWhen(true)] out Error402? value)` [402] · `TryGetError403OddsRelayDiscoveryApi([NotNullWhen(true)] out Error403OddsRelayDiscoveryApi? value)` [403] · `TryGetError404([NotNullWhen(true)] out Error404? value)` [404] · `TryGetError429OddsRelayDiscoveryApi([NotNullWhen(true)] out Error429OddsRelayDiscoveryApi? value)` [429] · `TryGetError500([NotNullWhen(true)] out Error500? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError503OddsRelayDiscoveryApi([NotNullWhen(true)] out Error503OddsRelayDiscoveryApi? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRawBoardRequest` | `src/Oddsrelay/Requests/Odds/GetRawBoardRequest.cs` |
| `Format` | `src/Oddsrelay/Models/Enums/Format.cs` |
| `OddsFormat` | `src/Oddsrelay/Models/Enums/OddsFormat.cs` |
| `DateFormat` | `src/Oddsrelay/Models/Enums/DateFormat.cs` |
| `ExchangesOnly` | `src/Oddsrelay/Models/Enums/ExchangesOnly.cs` |
| `IncludeLinks` | `src/Oddsrelay/Models/Enums/IncludeLinks.cs` |
| `IncludeLiquidity` | `src/Oddsrelay/Models/Enums/IncludeLiquidity.cs` |
| `V2OddsRawResponse` | `src/Oddsrelay/Models/AnyOf/V2OddsRawResponse.cs` |
| `GetRawBoardError` | `src/Oddsrelay/Errors/GetRawBoardError.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error402` | `src/Oddsrelay/Models/Error402.cs` |
| `Error403OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error403OddsRelayDiscoveryApi.cs` |
| `Error404` | `src/Oddsrelay/Models/Error404.cs` |
| `Error429OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error429OddsRelayDiscoveryApi.cs` |
| `Error500` | `src/Oddsrelay/Models/Error500.cs` |
| `Error503OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error503OddsRelayDiscoveryApi.cs` |

### GetRawEvent

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `GetRawEvent(GetRawEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `region` ← `Region`, `oddsFormat` ← `OddsFormat`, `dateFormat` ← `DateFormat`, `includeLinks` ← `IncludeLinks`, `includeLiquidity` ← `IncludeLiquidity`, `quote` ← `Quote`
- **Returns**: `V2OddsEventResponse`
- **Result**: `Task<ApiResult<V2OddsEventResponse, GetRawEventError>> GetRawEventAsResult(GetRawEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRawEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetError400([NotNullWhen(true)] out Error400? value)` [400] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [401] · `TryGetError402([NotNullWhen(true)] out Error402? value)` [402] · `TryGetError403OddsRelayDiscoveryApi([NotNullWhen(true)] out Error403OddsRelayDiscoveryApi? value)` [403] · `TryGetError404([NotNullWhen(true)] out Error404? value)` [404] · `TryGetError429OddsRelayDiscoveryApi([NotNullWhen(true)] out Error429OddsRelayDiscoveryApi? value)` [429] · `TryGetError500([NotNullWhen(true)] out Error500? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError503OddsRelayDiscoveryApi([NotNullWhen(true)] out Error503OddsRelayDiscoveryApi? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRawEventRequest` | `src/Oddsrelay/Requests/Odds/GetRawEventRequest.cs` |
| `OddsFormat` | `src/Oddsrelay/Models/Enums/OddsFormat.cs` |
| `DateFormat` | `src/Oddsrelay/Models/Enums/DateFormat.cs` |
| `IncludeLinks` | `src/Oddsrelay/Models/Enums/IncludeLinks.cs` |
| `IncludeLiquidity` | `src/Oddsrelay/Models/Enums/IncludeLiquidity.cs` |
| `V2OddsEventResponse` | `src/Oddsrelay/Models/AnyOf/V2OddsEventResponse.cs` |
| `GetRawEventError` | `src/Oddsrelay/Errors/GetRawEventError.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error402` | `src/Oddsrelay/Models/Error402.cs` |
| `Error403OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error403OddsRelayDiscoveryApi.cs` |
| `Error404` | `src/Oddsrelay/Models/Error404.cs` |
| `Error429OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error429OddsRelayDiscoveryApi.cs` |
| `Error500` | `src/Oddsrelay/Models/Error500.cs` |
| `Error503OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error503OddsRelayDiscoveryApi.cs` |

