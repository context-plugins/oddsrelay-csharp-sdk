using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// A matched board: <c>standard</c>, <c>2up</c>, <c>dutching</c>, <c>each-way</c>, <c>extra-place</c> or <c>bog</c>. The aliases <c>two-up</c>, <c>each_way</c> and <c>extra_place</c> are accepted and served as their canonical slug. Anything else is 404 <c>unknown_type</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type2GetMatchedBoard>))]
public sealed class Type2GetMatchedBoard : OpenStringEnum<Type2GetMatchedBoard>
{
    private Type2GetMatchedBoard(string value) : base(value)
    {
    }

    public static readonly Type2GetMatchedBoard Standard = new("standard");

    public static readonly Type2GetMatchedBoard _2Up = new("2up");

    public static readonly Type2GetMatchedBoard Dutching = new("dutching");

    public static readonly Type2GetMatchedBoard EachWay = new("each-way");

    public static readonly Type2GetMatchedBoard ExtraPlace = new("extra-place");

    public static readonly Type2GetMatchedBoard Bog = new("bog");

    public static readonly Type2GetMatchedBoard TwoUp = new("two-up");

    public static readonly Type2GetMatchedBoard EachWay2 = new("each_way");

    public static readonly Type2GetMatchedBoard ExtraPlace2 = new("extra_place");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> on_2Up,
        Func<TResult> onDutching,
        Func<TResult> onEachWay,
        Func<TResult> onExtraPlace,
        Func<TResult> onBog,
        Func<TResult> onTwoUp,
        Func<TResult> onEachWay2,
        Func<TResult> onExtraPlace2,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == _2Up => on_2Up(),
            _ when this == Dutching => onDutching(),
            _ when this == EachWay => onEachWay(),
            _ when this == ExtraPlace => onExtraPlace(),
            _ when this == Bog => onBog(),
            _ when this == TwoUp => onTwoUp(),
            _ when this == EachWay2 => onEachWay2(),
            _ when this == ExtraPlace2 => onExtraPlace2(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard,
        Action on_2Up,
        Action onDutching,
        Action onEachWay,
        Action onExtraPlace,
        Action onBog,
        Action onTwoUp,
        Action onEachWay2,
        Action onExtraPlace2,
        Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == _2Up) on_2Up();
        else if (this == Dutching) onDutching();
        else if (this == EachWay) onEachWay();
        else if (this == ExtraPlace) onExtraPlace();
        else if (this == Bog) onBog();
        else if (this == TwoUp) onTwoUp();
        else if (this == EachWay2) onEachWay2();
        else if (this == ExtraPlace2) onExtraPlace2();
        else otherwise(Value);
    }
}
