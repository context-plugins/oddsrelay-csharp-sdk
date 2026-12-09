using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Models;

public record HistoricalFile
{
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("tier")]
    public required Tier Tier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sport")]
    public required string Sport
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("day")]
    public required DateTimeOffset Day { get; init; }

    /// <summary>
    /// Bytes served: the gzip CSV as stored.
    /// </summary>
    [JsonPropertyName("size")]
    public required int Size { get; init; }

    /// <summary>
    /// Where to download it. An international region's listing names its region in the url (<c>?region=&lt;code&gt;</c>), so following it reads that region's file.
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Tokens to download it: /v2/pricing <c>regions.uk.historical.file_per_mb</c> per started 1,000,000 bytes of <c>size</c> (an international region: its own <c>regions.&lt;code&gt;.historical.file_per_mb</c>).
    /// </summary>
    [JsonPropertyName("cost")]
    public required int Cost { get; init; }

    /// <summary>
    /// <c>true</c>: the file holds bookmakers alone (no exchange row), as every file does while exchange history is switched off (each is then served cut to bookmakers). <c>false</c>: the file holds an exchange's rows (BETDAQ never; an international region's, <c>ca</c>'s STX).
    /// </summary>
    [JsonPropertyName("bookmakers_only")]
    public required bool BookmakersOnly { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
