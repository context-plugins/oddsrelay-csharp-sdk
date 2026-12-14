using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeGetMatchedBoard>))]
public sealed class TypeGetMatchedBoard : OpenStringEnum<TypeGetMatchedBoard>
{
    private TypeGetMatchedBoard(string value) : base(value)
    {
    }

    public static readonly TypeGetMatchedBoard Standard = new("standard");

    public static readonly TypeGetMatchedBoard _2Up = new("2up");

    public static readonly TypeGetMatchedBoard Dutching = new("dutching");

    public static readonly TypeGetMatchedBoard EachWay = new("each-way");

    public static readonly TypeGetMatchedBoard ExtraPlace = new("extra-place");

    public static readonly TypeGetMatchedBoard Bog = new("bog");

    public static readonly TypeGetMatchedBoard TwoUp = new("two-up");

    public static readonly TypeGetMatchedBoard EachWay2 = new("each_way");

    public static readonly TypeGetMatchedBoard ExtraPlace2 = new("extra_place");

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
