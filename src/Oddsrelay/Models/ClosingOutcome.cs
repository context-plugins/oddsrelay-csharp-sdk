using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;

namespace Oddsrelay.Models;

/// <summary>
/// One outcome's line on its event's kick-off day (UTC), up to kick-off: every column the closing file carries beside the event's, the venue's, the market's and the outcome's own (numbers as numbers, times as written). A bookmaker's price is <c>open_price</c> / <c>close_price</c>; the <c>_back_price</c>, <c>_lay_price</c> and <c>_available</c> pairs are a lay-quoting venue's, null for a bookmaker.
/// </summary>
public record ClosingOutcome
{
    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    /// <summary>
    /// 0, 1, … numbering outcomes of one name in one market.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ord")]
    public int? Ord { get; init; }

    /// <summary>
    /// When the outcome was first seen on its kick-off day (UTC; 00:00 if it was already listed); <c>open_price</c> is its price then.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("open_at")]
    public string? OpenAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("open_price")]
    public OpenPrice? OpenPrice { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("open_back_price")]
    public OpenBackPrice? OpenBackPrice { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("open_lay_price")]
    public OpenLayPrice? OpenLayPrice { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("open_available")]
    public OpenAvailable? OpenAvailable { get; init; }

    /// <summary>
    /// When its last state before kick-off was taken (null: none before it).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("close_at")]
    public string? CloseAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("close_price")]
    public ClosePrice? ClosePrice { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("close_back_price")]
    public CloseBackPrice? CloseBackPrice { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("close_lay_price")]
    public CloseLayPrice? CloseLayPrice { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("close_available")]
    public CloseAvailable? CloseAvailable { get; init; }

    /// <summary>
    /// The highest price on its kick-off day (UTC) up to kick-off.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("high")]
    public High? High { get; init; }

    /// <summary>
    /// The lowest price on its kick-off day (UTC) up to kick-off.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("low")]
    public Low? Low { get; init; }

    /// <summary>
    /// How many times the price moved on its kick-off day (UTC) up to kick-off.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("moves")]
    public int? Moves { get; init; }

    /// <summary>
    /// The same instant as <c>open_at</c>: when the outcome was first seen on its kick-off day (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("first_seen")]
    public string? FirstSeen { get; init; }

    /// <summary>
    /// When it was last on the board.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_seen")]
    public string? LastSeen { get; init; }

    /// <summary>
    /// true: still on the board after kick-off.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inplay_seen")]
    public bool? InplaySeen { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
