using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

public record Usage
{
    [JsonPropertyName("plan")]
    public required string? Plan { get; init; }

    [JsonPropertyName("rate_card")]
    public required string RateCard
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("account")]
    public required Account Account
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>remaining</c> and <c>limit</c> read <c>unlimited</c> on an unlimited account; null while the balance is unknown.
    /// </summary>
    [JsonPropertyName("tokens")]
    public required Tokens Tokens
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("regions")]
    public required IReadOnlyList<string> Regions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("key")]
    public required Key Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("flood_cap")]
    public required FloodCap FloodCap
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Your account's scope, or null when it has none: <c>{"products": {&lt;product&gt;: {&lt;axis&gt;: [values] | null}}}</c>. A product not listed is not readable; within one, a null axis means every value. The axes are each product's filters: <c>sports</c>, <c>markets</c>, <c>bookmakers</c>, <c>exchanges</c> on the six matched boards; <c>sports</c>, <c>markets</c>, <c>bookmakers</c> (venues of both kinds) on <c>raw</c>, which also answers <c>/v2/odds/event/{id}</c>. Products and axes are always listed in that order and each list sorted. A value a call names outside it is a 403 <c>*_not_in_plan</c> with <c>valid</c>; a filter left out is trimmed to it.
    /// </summary>
    [JsonPropertyName("scope")]
    public required IReadOnlyDictionary<string, JsonElement>? Scope
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The version of <c>scope</c>, raised by each change; null when the account has no scope.
    /// </summary>
    [JsonPropertyName("scope_version")]
    public required int? ScopeVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Usage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Plan.ValueEquals(other.Plan)
            && RateCard.ValueEquals(other.RateCard)
            && Account.ValueEquals(other.Account)
            && Tokens.ValueEquals(other.Tokens)
            && Regions.ValueEquals(other.Regions)
            && Key.ValueEquals(other.Key)
            && FloodCap.ValueEquals(other.FloodCap)
            && Scope.ValueEquals(other.Scope)
            && ScopeVersion.ValueEquals(other.ScopeVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Plan);
        hash.AddValue(RateCard);
        hash.AddValue(Account);
        hash.AddValue(Tokens);
        hash.AddValue(Regions);
        hash.AddValue(Key);
        hash.AddValue(FloodCap);
        hash.AddValue(Scope);
        hash.AddValue(ScopeVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
