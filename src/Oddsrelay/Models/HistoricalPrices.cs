using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;
using Oddsrelay.Core.Validation.Attributes;

namespace Oddsrelay.Models;

/// <summary>
/// Historical odds' prices in tokens, present only where they are sold.
/// </summary>
public record HistoricalPrices
{
    /// <summary>
    /// A snapshot page with events (<c>GET /v2/historical/odds/raw</c>).
    /// </summary>
    [JsonPropertyName("snapshot")]
    [Minimum(1)]
    public required int Snapshot { get; init; }

    /// <summary>
    /// An event-history page with rows (<c>GET /v2/historical/events/{id}/odds</c>).
    /// </summary>
    [JsonPropertyName("event")]
    [Minimum(1)]
    public required int Event { get; init; }

    /// <summary>
    /// A closing-lines page with events (<c>GET /v2/historical/closing</c>).
    /// </summary>
    [JsonPropertyName("closing")]
    [Minimum(1)]
    public required int Closing { get; init; }

    /// <summary>
    /// A file download, per started 1,000,000 bytes of its size (<c>GET /v2/historical/files/{tier}/{sport}/{file}</c>).
    /// </summary>
    [JsonPropertyName("file_per_mb")]
    [Minimum(1)]
    public required int FilePerMb { get; init; }

    /// <summary>
    /// N: closing lines from the last N complete UTC days before the archive's newest day cost 0 on the closing route (0: off).
    /// </summary>
    [JsonPropertyName("free_closing_days")]
    [Minimum(0)]
    public required int FreeClosingDays { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
