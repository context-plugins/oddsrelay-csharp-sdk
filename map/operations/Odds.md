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
- **Error**: `ApiException<GetMatchedBoardError>` — **Case A (typed)**
- **Error accessors**: `TryGetError429([NotNullWhen(true)] out Error429? value)` [400] · `TryGetError503([NotNullWhen(true)] out Error503? value)` [401] · `TryGetError4292([NotNullWhen(true)] out Error4292? value)` [402] · `TryGetError4032([NotNullWhen(true)] out Error4032? value)` [403] · `TryGetV2Odds404ErrorGetMatchedBoard([NotNullWhen(true)] out V2Odds404ErrorGetMatchedBoard? value)` [404] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [429] · `TryGetError400([NotNullWhen(true)] out Error400? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError403([NotNullWhen(true)] out Error403? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMatchedBoardRequest` | `src/Oddsrelay/Requests/Odds/GetMatchedBoardRequest.cs` |
| `Type2GetMatchedBoard` | `src/Oddsrelay/Models/Enums/Type2GetMatchedBoard.cs` |
| `FormatVariantXdiqbb` | `src/Oddsrelay/Models/Enums/FormatVariantXdiqbb.cs` |
| `OddsFormatVariantAcddzc` | `src/Oddsrelay/Models/Enums/OddsFormatVariantAcddzc.cs` |
| `DateFormatVariantYtqjes` | `src/Oddsrelay/Models/Enums/DateFormatVariantYtqjes.cs` |
| `V2OddsResponse` | `src/Oddsrelay/Models/AnyOf/V2OddsResponse.cs` |
| `GetMatchedBoardError` | `src/Oddsrelay/Errors/GetMatchedBoardError.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error503` | `src/Oddsrelay/Models/Error503.cs` |
| `Error4292` | `src/Oddsrelay/Models/Error4292.cs` |
| `Error4032` | `src/Oddsrelay/Models/Error4032.cs` |
| `V2Odds404ErrorGetMatchedBoard` | `src/Oddsrelay/Models/V2Odds404ErrorGetMatchedBoard.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error403` | `src/Oddsrelay/Models/Error403.cs` |

### GetRawBoard

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `GetRawBoard(GetRawBoardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AcceptEncoding`
- **Query params (wire ← C#)**: `region` ← `Region`, `format` ← `Format`, `oddsFormat` ← `OddsFormat`, `dateFormat` ← `DateFormat`, `sports` ← `Sports`, `sport` ← `Sport`, `leagues` ← `Leagues`, `bookmakers` ← `Bookmakers`, `requireBookmakers` ← `RequireBookmakers`, `markets` ← `Markets`, `eventIds` ← `EventIds`, `commenceTimeFrom` ← `CommenceTimeFrom`, `commenceTimeTo` ← `CommenceTimeTo`, `updatedSince` ← `UpdatedSince`, `exchangesOnly` ← `ExchangesOnly`, `includeLinks` ← `IncludeLinks`, `includeLiquidity` ← `IncludeLiquidity`, `cursor` ← `Cursor`, `limit` ← `Limit`, `quote` ← `Quote`
- **Returns**: `V2OddsRawResponse`
- **Error**: `ApiException<GetRawBoardError>` — **Case A (typed)**
- **Error accessors**: `TryGetError429([NotNullWhen(true)] out Error429? value)` [400] · `TryGetError503([NotNullWhen(true)] out Error503? value)` [401] · `TryGetError4292([NotNullWhen(true)] out Error4292? value)` [402] · `TryGetError4032([NotNullWhen(true)] out Error4032? value)` [403] · `TryGetV2OddsRaw404ErrorGetRawBoard([NotNullWhen(true)] out V2OddsRaw404ErrorGetRawBoard? value)` [404] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [429] · `TryGetError400([NotNullWhen(true)] out Error400? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError403([NotNullWhen(true)] out Error403? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRawBoardRequest` | `src/Oddsrelay/Requests/Odds/GetRawBoardRequest.cs` |
| `FormatVariantXdiqbb` | `src/Oddsrelay/Models/Enums/FormatVariantXdiqbb.cs` |
| `OddsFormatVariantAcddzc` | `src/Oddsrelay/Models/Enums/OddsFormatVariantAcddzc.cs` |
| `DateFormatVariantYtqjes` | `src/Oddsrelay/Models/Enums/DateFormatVariantYtqjes.cs` |
| `BookmakersOnlyGetRawBoard` | `src/Oddsrelay/Models/Enums/BookmakersOnlyGetRawBoard.cs` |
| `BookmakersOnlyVariantQidgfg` | `src/Oddsrelay/Models/Enums/BookmakersOnlyVariantQidgfg.cs` |
| `BookmakersOnlyVariantVgaztr` | `src/Oddsrelay/Models/Enums/BookmakersOnlyVariantVgaztr.cs` |
| `V2OddsRawResponse` | `src/Oddsrelay/Models/AnyOf/V2OddsRawResponse.cs` |
| `GetRawBoardError` | `src/Oddsrelay/Errors/GetRawBoardError.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error503` | `src/Oddsrelay/Models/Error503.cs` |
| `Error4292` | `src/Oddsrelay/Models/Error4292.cs` |
| `Error4032` | `src/Oddsrelay/Models/Error4032.cs` |
| `V2OddsRaw404ErrorGetRawBoard` | `src/Oddsrelay/Models/V2OddsRaw404ErrorGetRawBoard.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error403` | `src/Oddsrelay/Models/Error403.cs` |

### GetRawEvent

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `GetRawEvent(GetRawEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `region` ← `Region`, `oddsFormat` ← `OddsFormat`, `dateFormat` ← `DateFormat`, `includeLinks` ← `IncludeLinks`, `includeLiquidity` ← `IncludeLiquidity`, `quote` ← `Quote`
- **Returns**: `V2OddsEventResponse`
- **Error**: `ApiException<GetRawEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetError429([NotNullWhen(true)] out Error429? value)` [400] · `TryGetError503([NotNullWhen(true)] out Error503? value)` [401] · `TryGetError4292([NotNullWhen(true)] out Error4292? value)` [402] · `TryGetError4032([NotNullWhen(true)] out Error4032? value)` [403] · `TryGetV2OddsEvent404ErrorGetRawEvent([NotNullWhen(true)] out V2OddsEvent404ErrorGetRawEvent? value)` [404] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [429] · `TryGetError400([NotNullWhen(true)] out Error400? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError403([NotNullWhen(true)] out Error403? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRawEventRequest` | `src/Oddsrelay/Requests/Odds/GetRawEventRequest.cs` |
| `OddsFormatVariantAcddzc` | `src/Oddsrelay/Models/Enums/OddsFormatVariantAcddzc.cs` |
| `DateFormatVariantYtqjes` | `src/Oddsrelay/Models/Enums/DateFormatVariantYtqjes.cs` |
| `BookmakersOnlyVariantQidgfg` | `src/Oddsrelay/Models/Enums/BookmakersOnlyVariantQidgfg.cs` |
| `BookmakersOnlyVariantVgaztr` | `src/Oddsrelay/Models/Enums/BookmakersOnlyVariantVgaztr.cs` |
| `V2OddsEventResponse` | `src/Oddsrelay/Models/AnyOf/V2OddsEventResponse.cs` |
| `GetRawEventError` | `src/Oddsrelay/Errors/GetRawEventError.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error503` | `src/Oddsrelay/Models/Error503.cs` |
| `Error4292` | `src/Oddsrelay/Models/Error4292.cs` |
| `Error4032` | `src/Oddsrelay/Models/Error4032.cs` |
| `V2OddsEvent404ErrorGetRawEvent` | `src/Oddsrelay/Models/V2OddsEvent404ErrorGetRawEvent.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error403` | `src/Oddsrelay/Models/Error403.cs` |

