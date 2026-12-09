<!-- Generated file — do not edit; regenerated with the SDK. -->

# HistoricalApi — operations

Accessor: `client.HistoricalApi` · Source: `src/Oddsrelay/Api/HistoricalApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHistoricalClosing

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `GetHistoricalClosing(GetHistoricalClosingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`, `Sports`
- **Query params (wire ← C#)**: `date` ← `Date`, `sports` ← `Sports`, `region` ← `Region`, `bookmakers` ← `Bookmakers`, `exchanges` ← `Exchanges`, `markets` ← `Markets`, `exchangesOnly` ← `ExchangesOnly`, `bookmakersOnly` ← `BookmakersOnly`, `limit` ← `Limit`, `cursor` ← `Cursor`, `quote` ← `Quote`
- **Returns**: `V2HistoricalClosingResponse`
- **Error**: `ApiException<GetHistoricalClosingError>` — **Case A (typed)**
- **Error accessors**: `TryGetError429([NotNullWhen(true)] out Error429? value)` [400] · `TryGetError503([NotNullWhen(true)] out Error503? value)` [401] · `TryGetError4292([NotNullWhen(true)] out Error4292? value)` [402] · `TryGetError4032([NotNullWhen(true)] out Error4032? value)` [403] · `TryGetV2HistoricalClosing404ErrorGetHistoricalClosing([NotNullWhen(true)] out V2HistoricalClosing404ErrorGetHistoricalClosing? value)` [404] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [429] · `TryGetError400([NotNullWhen(true)] out Error400? value)` [500] · `TryGetError403([NotNullWhen(true)] out Error403? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHistoricalClosingRequest` | `src/Oddsrelay/Requests/HistoricalApi/GetHistoricalClosingRequest.cs` |
| `RegionVariantVqsiro` | `src/Oddsrelay/Models/Enums/RegionVariantVqsiro.cs` |
| `ExchangesOnlyVariantOmqhuy` | `src/Oddsrelay/Models/Enums/ExchangesOnlyVariantOmqhuy.cs` |
| `BookmakersOnlyVariantByvjxx` | `src/Oddsrelay/Models/Enums/BookmakersOnlyVariantByvjxx.cs` |
| `V2HistoricalClosingResponse` | `src/Oddsrelay/Models/AnyOf/V2HistoricalClosingResponse.cs` |
| `GetHistoricalClosingError` | `src/Oddsrelay/Errors/GetHistoricalClosingError.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error503` | `src/Oddsrelay/Models/Error503.cs` |
| `Error4292` | `src/Oddsrelay/Models/Error4292.cs` |
| `Error4032` | `src/Oddsrelay/Models/Error4032.cs` |
| `V2HistoricalClosing404ErrorGetHistoricalClosing` | `src/Oddsrelay/Models/V2HistoricalClosing404ErrorGetHistoricalClosing.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error403` | `src/Oddsrelay/Models/Error403.cs` |

### GetHistoricalEventOdds

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `GetHistoricalEventOdds(GetHistoricalEventOddsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `From`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `region` ← `Region`, `oddsFormat` ← `OddsFormat`, `bookmakers` ← `Bookmakers`, `exchanges` ← `Exchanges`, `markets` ← `Markets`, `exchangesOnly` ← `ExchangesOnly`, `bookmakersOnly` ← `BookmakersOnly`, `limit` ← `Limit`, `cursor` ← `Cursor`, `quote` ← `Quote`
- **Returns**: `V2HistoricalEventsOddsResponse`
- **Error**: `ApiException<GetHistoricalEventOddsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError429([NotNullWhen(true)] out Error429? value)` [400] · `TryGetError503([NotNullWhen(true)] out Error503? value)` [401] · `TryGetError4292([NotNullWhen(true)] out Error4292? value)` [402] · `TryGetError4032([NotNullWhen(true)] out Error4032? value)` [403] · `TryGetV2HistoricalEventsOdds404ErrorGetHistoricalEventOdds([NotNullWhen(true)] out V2HistoricalEventsOdds404ErrorGetHistoricalEventOdds? value)` [404] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [429] · `TryGetError400([NotNullWhen(true)] out Error400? value)` [500] · `TryGetError403([NotNullWhen(true)] out Error403? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHistoricalEventOddsRequest` | `src/Oddsrelay/Requests/HistoricalApi/GetHistoricalEventOddsRequest.cs` |
| `RegionVariantVqsiro` | `src/Oddsrelay/Models/Enums/RegionVariantVqsiro.cs` |
| `OddsFormatVariantAcddzc` | `src/Oddsrelay/Models/Enums/OddsFormatVariantAcddzc.cs` |
| `ExchangesOnlyVariantOmqhuy` | `src/Oddsrelay/Models/Enums/ExchangesOnlyVariantOmqhuy.cs` |
| `BookmakersOnlyVariantByvjxx` | `src/Oddsrelay/Models/Enums/BookmakersOnlyVariantByvjxx.cs` |
| `V2HistoricalEventsOddsResponse` | `src/Oddsrelay/Models/AnyOf/V2HistoricalEventsOddsResponse.cs` |
| `GetHistoricalEventOddsError` | `src/Oddsrelay/Errors/GetHistoricalEventOddsError.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error503` | `src/Oddsrelay/Models/Error503.cs` |
| `Error4292` | `src/Oddsrelay/Models/Error4292.cs` |
| `Error4032` | `src/Oddsrelay/Models/Error4032.cs` |
| `V2HistoricalEventsOdds404ErrorGetHistoricalEventOdds` | `src/Oddsrelay/Models/V2HistoricalEventsOdds404ErrorGetHistoricalEventOdds.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error403` | `src/Oddsrelay/Models/Error403.cs` |

### GetHistoricalFile

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `GetHistoricalFile(GetHistoricalFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tier`, `Sport`, `File`
- **Query params (wire ← C#)**: `region` ← `Region`, `quote` ← `Quote`
- **Returns**: `BinaryContent`
- **Error**: `ApiException<GetHistoricalFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetError429([NotNullWhen(true)] out Error429? value)` [400] · `TryGetError503([NotNullWhen(true)] out Error503? value)` [401] · `TryGetError4292([NotNullWhen(true)] out Error4292? value)` [402] · `TryGetError4032([NotNullWhen(true)] out Error4032? value)` [403] · `TryGetV2HistoricalFilesFile404ErrorGetHistoricalFile([NotNullWhen(true)] out V2HistoricalFilesFile404ErrorGetHistoricalFile? value)` [404] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [429] · `TryGetError400([NotNullWhen(true)] out Error400? value)` [500] · `TryGetError403([NotNullWhen(true)] out Error403? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHistoricalFileRequest` | `src/Oddsrelay/Requests/HistoricalApi/GetHistoricalFileRequest.cs` |
| `TierGetHistoricalFile` | `src/Oddsrelay/Models/Enums/TierGetHistoricalFile.cs` |
| `RegionVariantVqsiro` | `src/Oddsrelay/Models/Enums/RegionVariantVqsiro.cs` |
| `GetHistoricalFileError` | `src/Oddsrelay/Errors/GetHistoricalFileError.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error503` | `src/Oddsrelay/Models/Error503.cs` |
| `Error4292` | `src/Oddsrelay/Models/Error4292.cs` |
| `Error4032` | `src/Oddsrelay/Models/Error4032.cs` |
| `V2HistoricalFilesFile404ErrorGetHistoricalFile` | `src/Oddsrelay/Models/V2HistoricalFilesFile404ErrorGetHistoricalFile.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error403` | `src/Oddsrelay/Models/Error403.cs` |

### GetHistoricalRaw

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `GetHistoricalRaw(GetHistoricalRawRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`, `Sports`, `AcceptEncoding`
- **Query params (wire ← C#)**: `date` ← `Date`, `sports` ← `Sports`, `region` ← `Region`, `format` ← `Format`, `oddsFormat` ← `OddsFormat`, `dateFormat` ← `DateFormat`, `bookmakers` ← `Bookmakers`, `exchanges` ← `Exchanges`, `markets` ← `Markets`, `eventIds` ← `EventIds`, `exchangesOnly` ← `ExchangesOnly`, `bookmakersOnly` ← `BookmakersOnly`, `includeLiquidity` ← `IncludeLiquidity`, `limit` ← `Limit`, `cursor` ← `Cursor`, `quote` ← `Quote`
- **Returns**: `V2HistoricalOddsRawResponse`
- **Error**: `ApiException<GetHistoricalRawError>` — **Case A (typed)**
- **Error accessors**: `TryGetError429([NotNullWhen(true)] out Error429? value)` [400] · `TryGetError503([NotNullWhen(true)] out Error503? value)` [401] · `TryGetError4292([NotNullWhen(true)] out Error4292? value)` [402] · `TryGetError4032([NotNullWhen(true)] out Error4032? value)` [403] · `TryGetV2HistoricalOddsRaw404ErrorGetHistoricalRaw([NotNullWhen(true)] out V2HistoricalOddsRaw404ErrorGetHistoricalRaw? value)` [404] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [429] · `TryGetError400([NotNullWhen(true)] out Error400? value)` [500] · `TryGetError403([NotNullWhen(true)] out Error403? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHistoricalRawRequest` | `src/Oddsrelay/Requests/HistoricalApi/GetHistoricalRawRequest.cs` |
| `RegionVariantVqsiro` | `src/Oddsrelay/Models/Enums/RegionVariantVqsiro.cs` |
| `FormatVariantXdiqbb` | `src/Oddsrelay/Models/Enums/FormatVariantXdiqbb.cs` |
| `OddsFormatVariantAcddzc` | `src/Oddsrelay/Models/Enums/OddsFormatVariantAcddzc.cs` |
| `DateFormatGetHistoricalRaw` | `src/Oddsrelay/Models/Enums/DateFormatGetHistoricalRaw.cs` |
| `ExchangesOnlyVariantOmqhuy` | `src/Oddsrelay/Models/Enums/ExchangesOnlyVariantOmqhuy.cs` |
| `BookmakersOnlyVariantByvjxx` | `src/Oddsrelay/Models/Enums/BookmakersOnlyVariantByvjxx.cs` |
| `IncludeLiquidityGetHistoricalRaw` | `src/Oddsrelay/Models/Enums/IncludeLiquidityGetHistoricalRaw.cs` |
| `V2HistoricalOddsRawResponse` | `src/Oddsrelay/Models/AnyOf/V2HistoricalOddsRawResponse.cs` |
| `GetHistoricalRawError` | `src/Oddsrelay/Errors/GetHistoricalRawError.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error503` | `src/Oddsrelay/Models/Error503.cs` |
| `Error4292` | `src/Oddsrelay/Models/Error4292.cs` |
| `Error4032` | `src/Oddsrelay/Models/Error4032.cs` |
| `V2HistoricalOddsRaw404ErrorGetHistoricalRaw` | `src/Oddsrelay/Models/V2HistoricalOddsRaw404ErrorGetHistoricalRaw.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error403` | `src/Oddsrelay/Models/Error403.cs` |

### ListHistoricalFiles

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `ListHistoricalFiles(ListHistoricalFilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `tier` ← `Tier`, `sports` ← `Sports`, `from` ← `From`, `to` ← `To`, `region` ← `Region`
- **Returns**: `FilesEnvelope`
- **Error**: `ApiException<ListHistoricalFilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError429([NotNullWhen(true)] out Error429? value)` [400] · `TryGetError503([NotNullWhen(true)] out Error503? value)` [401] · `TryGetError4032([NotNullWhen(true)] out Error4032? value)` [403] · `TryGetV2HistoricalFiles404ErrorListHistoricalFiles([NotNullWhen(true)] out V2HistoricalFiles404ErrorListHistoricalFiles? value)` [404] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [429] · `TryGetError400([NotNullWhen(true)] out Error400? value)` [500] · `TryGetError403([NotNullWhen(true)] out Error403? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListHistoricalFilesRequest` | `src/Oddsrelay/Requests/HistoricalApi/ListHistoricalFilesRequest.cs` |
| `TierListHistoricalFiles` | `src/Oddsrelay/Models/Enums/TierListHistoricalFiles.cs` |
| `RegionVariantVqsiro` | `src/Oddsrelay/Models/Enums/RegionVariantVqsiro.cs` |
| `FilesEnvelope` | `src/Oddsrelay/Models/FilesEnvelope.cs` |
| `ListHistoricalFilesError` | `src/Oddsrelay/Errors/ListHistoricalFilesError.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error503` | `src/Oddsrelay/Models/Error503.cs` |
| `Error4032` | `src/Oddsrelay/Models/Error4032.cs` |
| `V2HistoricalFiles404ErrorListHistoricalFiles` | `src/Oddsrelay/Models/V2HistoricalFiles404ErrorListHistoricalFiles.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error403` | `src/Oddsrelay/Models/Error403.cs` |

