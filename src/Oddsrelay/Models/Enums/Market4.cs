using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Market4>))]
public sealed class Market4 : OpenStringEnum<Market4>
{
    private Market4(string value) : base(value)
    {
    }

    public static readonly Market4 H2H = new("h2h");

    public static readonly Market4 Totals = new("totals");

    public static readonly Market4 Btts = new("btts");

    public static readonly Market4 CorrectScore = new("correct_score");

    public static readonly Market4 DoubleChance = new("double_chance");

    public static readonly Market4 DrawNoBet = new("draw_no_bet");

    public static readonly Market4 HalfTimeFullTime = new("half_time_full_time");

    public static readonly Market4 Win = new("win");

    public TResult Match<TResult>(Func<TResult> onH2H,
        Func<TResult> onTotals,
        Func<TResult> onBtts,
        Func<TResult> onCorrectScore,
        Func<TResult> onDoubleChance,
        Func<TResult> onDrawNoBet,
        Func<TResult> onHalfTimeFullTime,
        Func<TResult> onWin,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == H2H => onH2H(),
            _ when this == Totals => onTotals(),
            _ when this == Btts => onBtts(),
            _ when this == CorrectScore => onCorrectScore(),
            _ when this == DoubleChance => onDoubleChance(),
            _ when this == DrawNoBet => onDrawNoBet(),
            _ when this == HalfTimeFullTime => onHalfTimeFullTime(),
            _ when this == Win => onWin(),
            _ => otherwise(Value)
        };

    public void Match(Action onH2H,
        Action onTotals,
        Action onBtts,
        Action onCorrectScore,
        Action onDoubleChance,
        Action onDrawNoBet,
        Action onHalfTimeFullTime,
        Action onWin,
        Action<string> otherwise)
    {
        if (this == H2H) onH2H();
        else if (this == Totals) onTotals();
        else if (this == Btts) onBtts();
        else if (this == CorrectScore) onCorrectScore();
        else if (this == DoubleChance) onDoubleChance();
        else if (this == DrawNoBet) onDrawNoBet();
        else if (this == HalfTimeFullTime) onHalfTimeFullTime();
        else if (this == Win) onWin();
        else otherwise(Value);
    }
}
