using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// <c>uk</c>, the archive's own region (default), or one international code. Each of the 20 international codes is its own archive of its own venues: bookmakers, and in <c>ca</c> also STX (<c>stx_ca</c>, Ontario's betting exchange, as /v2/odds/raw serves it there: its back prices under each market's key, its lay prices under <c>&lt;key&gt;_lay</c>; <c>bookmakersOnly=true</c> leaves it out, and a file's <c>bookmakers_only</c> says whether the file holds its rows), recorded from 2026-11-16T05:50Z, the lane's first checkpoint (its first day 2026-11-16: an instant before that day is 400 <c>date_out_of_range</c> with <c>earliest</c> 2026-11-16T00:00:00.000Z, one inside it before the first checkpoint 404 <c>no_history</c>), <c>gr</c> from its switch-on at 2026-11-16T18:19Z (a <c>gr</c> page asked for before it is empty, and free), with uk's tiers, release lag and rules. Outside the regions your key reads: 403 <c>region_not_in_scope</c>; any other code is 404 <c>unknown_region</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RegionVariantVqsiro>))]
public sealed class RegionVariantVqsiro : OpenStringEnum<RegionVariantVqsiro>
{
    private RegionVariantVqsiro(string value) : base(value)
    {
    }

    public static readonly RegionVariantVqsiro Uk = new("uk");

    public static readonly RegionVariantVqsiro Za = new("za");

    public static readonly RegionVariantVqsiro Ng = new("ng");

    public static readonly RegionVariantVqsiro Us = new("us");

    public static readonly RegionVariantVqsiro Tz = new("tz");

    public static readonly RegionVariantVqsiro Ke = new("ke");

    public static readonly RegionVariantVqsiro Gh = new("gh");

    public static readonly RegionVariantVqsiro Au = new("au");

    public static readonly RegionVariantVqsiro Ca = new("ca");

    public static readonly RegionVariantVqsiro Zm = new("zm");

    public static readonly RegionVariantVqsiro Ug = new("ug");

    public static readonly RegionVariantVqsiro Cm = new("cm");

    public static readonly RegionVariantVqsiro Ci = new("ci");

    public static readonly RegionVariantVqsiro Sn = new("sn");

    public static readonly RegionVariantVqsiro Cd = new("cd");

    public static readonly RegionVariantVqsiro Mz = new("mz");

    public static readonly RegionVariantVqsiro Mw = new("mw");

    public static readonly RegionVariantVqsiro Nz = new("nz");

    public static readonly RegionVariantVqsiro Rw = new("rw");

    public static readonly RegionVariantVqsiro Global = new("global");

    public static readonly RegionVariantVqsiro Gr = new("gr");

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
