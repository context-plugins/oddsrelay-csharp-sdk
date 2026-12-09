using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Models;

/// <summary>
/// A bookmaker quote is <c>{name, price}</c>. An exchange's back quote is <c>{name, price, back_available}</c>; a venue quoting a lay side is <c>{name, back_price, lay_price, available}</c>, and racing's combined exchange row is <c>{name, back_price, lay_price, available, back_available}</c>. Both stakes are in GBP and are the BACKER'S STAKE that can be matched at that price at the venue's latest read, on every exchange (Betfair Exchange, Matchbook, Smarkets): <c>available</c> beside <c>lay_price</c> (a layer's liability there is <c>available</c> x (<c>lay_price</c> - 1)), <c>back_available</c> beside the back price (<c>price</c>, or racing's <c>back_price</c>). Both are left out under <c>includeLiquidity=false</c>, and <c>back_available</c> wherever the venue gave no back stake. No commission is applied. Where known, an outcome also carries <c>side</c> and <c>point</c> (both after every other field): <c>side</c> is which side of the EVENT the outcome is, <c>point</c> its line. Raw keeps every venue's own names, so on an h2h market <c>side</c> says which team a spelling names (<c>HOU Texans</c> under <c>Houston Texans v Indianapolis Colts</c> is <c>home</c>), and on a handicap market <c>side</c> is the truth while the word <c>Home</c> or <c>Away</c> in <c>name</c> is the BOOKMAKER's own listing order: venues list a US game either way round, so one venue's <c>Home +7.5 Points</c> can be the event's away team (<c>side: away</c>, <c>point: 7.5</c>). On a player market, an outcome also says WHO: <c>description</c> is the player, one spelling of him across venues, events and regions (after <c>point</c>, the-odds-api's field for it), and a player prop (<c>Hunter Dickinson: Over 22.5 Points</c>) carries its <c>side</c> (<c>over</c> or <c>under</c>) and <c>point</c> (22.5) too. <c>name</c> is never changed.
/// </summary>
public record RawOutcome
{
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price")]
    public Price? Price { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("back_price")]
    public BackPrice? BackPrice { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lay_price")]
    public LayPrice? LayPrice { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("available")]
    public double? Available { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("back_available")]
    public double? BackAvailable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("side")]
    public Side? Side { get; init; }

    /// <summary>
    /// The line, exactly as <c>name</c> reads it: signed on a handicap (<c>Home -12.5 Points</c> is -12.5, <c>Away +7 Points</c> is 7), unsigned on a total (<c>Over 43.5 Points</c> is 43.5) — the same field as a matched outcome's <c>point</c>. On a handicap it is the line of the team <c>side</c> names, so the event's home team's even-money line has one sign at every venue whatever <c>name</c> says. On a player prop it is the player's line (<c>Hunter Dickinson: Over 22.5 Points</c> is 22.5). Absent where the market has no line or <c>name</c> does not follow <c>&lt;Home|Away|Over|Under&gt; &lt;line&gt; [&lt;unit&gt;] [(&lt;period&gt;)]</c> (a player prop: <c>&lt;player&gt;: &lt;Over|Under&gt; &lt;line&gt; &lt;stat&gt; [(&lt;period&gt;)]</c>); given even where <c>side</c> is not known.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("point")]
    public double? Point { get; init; }

    /// <summary>
    /// The player this outcome is about, on a player market: a player prop (every <c>player_*</c> key), a goalscorer market (<c>first_goalscorer</c>, <c>last_goalscorer</c>, <c>goalscorer_2plus</c>, <c>goalscorer_hattrick</c>) or a cricket player market (<c>top_batsman</c>, <c>top_bowler</c> and their <c>_home</c>/<c>_away</c>, <c>player_of_the_match</c>), each with its periods and its exchange <c>_lay</c> market. ONE spelling of the player on every venue, event and region where we know him: <c>Stansfield, J</c>, <c>J Stansfield</c> and <c>Jay Stansfield</c> all read <c>Jay Stansfield</c>, so a player is matched across venues by <c>description</c> alone. Never another player: where two spellings cannot be shown to be one man (a name two players could have, a spelling not yet confirmed), the venue's own spelling is kept, written <c>First Last</c> (<c>Akman, Hamza</c> reads <c>Hamza Akman</c>). In one bookmaker's market two of its own spellings never share a <c>description</c> (each keeps its own), so (<c>description</c>, <c>side</c>, <c>point</c>) names one outcome there. Absent on an outcome that names no player (<c>No Goalscorer</c>) and on every other market. It can change for an outcome when our nightly name review learns or renames the player; follow one price by the event id, the market and <c>name</c>, which never change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
