using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// Which side of the event this outcome is: <c>home</c> and <c>away</c> are the event's own <c>home_team</c> and <c>away_team</c> IN THIS SAME REPLY (read it against them, never against another region's reply: one event id can be listed the other way round on another region), <c>draw</c> the draw, <c>over</c> and <c>under</c> a total's. Given on h2h, 3-way h2h, draw-no-bet and half-time result markets (and their periods), handicaps and asian handicaps, totals (<c>over_under</c> and its periods) and player props (every <c>player_*</c> key and its periods: <c>over</c> or <c>under</c>, the player's own line), each with its exchange <c>_lay</c> market; on a handicap it outranks the <c>Home</c>/<c>Away</c> in <c>name</c>. ABSENT means not applicable (other markets, races, outrights, an event with no teams) or NOT KNOWN: a side is given only when the venue's own listing places the outcome exactly, never guessed — absent never means "neither". It can appear later for an outcome that had none (the venue's listing is placed against the event once identified), and a value changes only when the venue really relists the match the other way round; never otherwise.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Side>))]
public sealed class Side : OpenStringEnum<Side>
{
    private Side(string value) : base(value)
    {
    }

    public static readonly Side Home = new("home");

    public static readonly Side Away = new("away");

    public static readonly Side Draw = new("draw");

    public static readonly Side Over = new("over");

    public static readonly Side Under = new("under");

    public TResult Match<TResult>(Func<TResult> onHome,
        Func<TResult> onAway,
        Func<TResult> onDraw,
        Func<TResult> onOver,
        Func<TResult> onUnder,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Home => onHome(),
            _ when this == Away => onAway(),
            _ when this == Draw => onDraw(),
            _ when this == Over => onOver(),
            _ when this == Under => onUnder(),
            _ => otherwise(Value)
        };

    public void Match(Action onHome,
        Action onAway,
        Action onDraw,
        Action onOver,
        Action onUnder,
        Action<string> otherwise)
    {
        if (this == Home) onHome();
        else if (this == Away) onAway();
        else if (this == Draw) onDraw();
        else if (this == Over) onOver();
        else if (this == Under) onUnder();
        else otherwise(Value);
    }
}
