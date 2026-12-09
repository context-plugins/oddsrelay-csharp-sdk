using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Region>))]
public sealed class Region : OpenStringEnum<Region>
{
    private Region(string value) : base(value)
    {
    }

    public static readonly Region Uk = new("uk");

    public static readonly Region Za = new("za");

    public static readonly Region Ng = new("ng");

    public static readonly Region Us = new("us");

    public static readonly Region Tz = new("tz");

    public static readonly Region Ke = new("ke");

    public static readonly Region Gh = new("gh");

    public static readonly Region Au = new("au");

    public static readonly Region Ca = new("ca");

    public static readonly Region Zm = new("zm");

    public static readonly Region Ug = new("ug");

    public static readonly Region Cm = new("cm");

    public static readonly Region Ci = new("ci");

    public static readonly Region Sn = new("sn");

    public static readonly Region Cd = new("cd");

    public static readonly Region Mz = new("mz");

    public static readonly Region Mw = new("mw");

    public static readonly Region Nz = new("nz");

    public static readonly Region Rw = new("rw");

    public static readonly Region Global = new("global");

    public static readonly Region Gr = new("gr");

    public TResult Match<TResult>(Func<TResult> onUk,
        Func<TResult> onZa,
        Func<TResult> onNg,
        Func<TResult> onUs,
        Func<TResult> onTz,
        Func<TResult> onKe,
        Func<TResult> onGh,
        Func<TResult> onAu,
        Func<TResult> onCa,
        Func<TResult> onZm,
        Func<TResult> onUg,
        Func<TResult> onCm,
        Func<TResult> onCi,
        Func<TResult> onSn,
        Func<TResult> onCd,
        Func<TResult> onMz,
        Func<TResult> onMw,
        Func<TResult> onNz,
        Func<TResult> onRw,
        Func<TResult> onGlobal,
        Func<TResult> onGr,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Uk => onUk(),
            _ when this == Za => onZa(),
            _ when this == Ng => onNg(),
            _ when this == Us => onUs(),
            _ when this == Tz => onTz(),
            _ when this == Ke => onKe(),
            _ when this == Gh => onGh(),
            _ when this == Au => onAu(),
            _ when this == Ca => onCa(),
            _ when this == Zm => onZm(),
            _ when this == Ug => onUg(),
            _ when this == Cm => onCm(),
            _ when this == Ci => onCi(),
            _ when this == Sn => onSn(),
            _ when this == Cd => onCd(),
            _ when this == Mz => onMz(),
            _ when this == Mw => onMw(),
            _ when this == Nz => onNz(),
            _ when this == Rw => onRw(),
            _ when this == Global => onGlobal(),
            _ when this == Gr => onGr(),
            _ => otherwise(Value)
        };

    public void Match(Action onUk,
        Action onZa,
        Action onNg,
        Action onUs,
        Action onTz,
        Action onKe,
        Action onGh,
        Action onAu,
        Action onCa,
        Action onZm,
        Action onUg,
        Action onCm,
        Action onCi,
        Action onSn,
        Action onCd,
        Action onMz,
        Action onMw,
        Action onNz,
        Action onRw,
        Action onGlobal,
        Action onGr,
        Action<string> otherwise)
    {
        if (this == Uk) onUk();
        else if (this == Za) onZa();
        else if (this == Ng) onNg();
        else if (this == Us) onUs();
        else if (this == Tz) onTz();
        else if (this == Ke) onKe();
        else if (this == Gh) onGh();
        else if (this == Au) onAu();
        else if (this == Ca) onCa();
        else if (this == Zm) onZm();
        else if (this == Ug) onUg();
        else if (this == Cm) onCm();
        else if (this == Ci) onCi();
        else if (this == Sn) onSn();
        else if (this == Cd) onCd();
        else if (this == Mz) onMz();
        else if (this == Mw) onMw();
        else if (this == Nz) onNz();
        else if (this == Rw) onRw();
        else if (this == Global) onGlobal();
        else if (this == Gr) onGr();
        else otherwise(Value);
    }
}
