using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Models;

public record Error13
{
    /// <summary>
    /// Stable machine code; branch on this, never on <c>message</c>.
    /// </summary>
    [JsonPropertyName("code")]
    public string Code { get; } = "since_expired";

    /// <summary>
    /// Human text; may change.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>or_req_</c> + 32 hex, as <c>X-OddsRelay-Request-Id</c>.
    /// </summary>
    [JsonPropertyName("request_id")]
    public required string RequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeEnum? Type { get; init; }

    /// <summary>
    /// <c>unknown_sport</c> (sport key bases), <c>unknown_bookmaker</c>, <c>unknown_exchange</c>, <c>bookmaker_not_in_plan</c> (your plan's bookmakers, or your account scope's, in the call's region), <c>sport_not_in_plan</c>, <c>market_not_in_plan</c> and <c>exchange_not_in_plan</c> (the scope's list for that product): the values accepted, sorted. <c>unknown_market</c>: the market keys this product carries, sorted (keyless <c>/v2/coverage</c>'s <c>markets</c>); a key another product carries may also be accepted on this route, and matches nothing here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("valid")]
    public IReadOnlyList<string>? Valid { get; init; }

    /// <summary>
    /// <c>unknown_market</c> only, when another product carries the market: those products, sorted, as the <c>{type}</c> of <c>/v2/odds/{type}</c> (or <c>raw</c>). Left out when no product carries it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("products")]
    public IReadOnlyList<string>? Products { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public Reason? Reason { get; init; }

    /// <summary>
    /// <c>account_suspended</c> only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dashboard_url")]
    public string? DashboardUrl { get; init; }

    /// <summary>
    /// <c>date_out_of_range</c> only: the region's floor — nothing earlier is ever served. On <c>uk</c> 2026-10-15T00:00:00.000Z (the recorded data starts 2026-10-17T00:00:00Z: an instant between the two is 404 <c>no_history</c>); on an international code its archive's first day, 2026-11-16T00:00:00.000Z.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("earliest")]
    public string? Earliest { get; init; }

    /// <summary>
    /// <c>date_out_of_range</c> only: the archive's newest instant — its newest checkpoint's board version plus one hour (checkpoints are cut nightly for the previous UTC day).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latest")]
    public string? Latest { get; init; }

    /// <summary>
    /// The oldest <c>since</c> this lane serves now.
    /// </summary>
    [JsonPropertyName("oldest_since")]
    [RegularExpression("^[0-9a-f]{8}\\.[0-9]+$")]
    public required string OldestSince
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Error13? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Code.ValueEquals(other.Code)
            && Message.ValueEquals(other.Message)
            && RequestId.ValueEquals(other.RequestId)
            && Type.ValueEquals(other.Type)
            && Valid.ValueEquals(other.Valid)
            && Products.ValueEquals(other.Products)
            && Reason.ValueEquals(other.Reason)
            && DashboardUrl.ValueEquals(other.DashboardUrl)
            && Earliest.ValueEquals(other.Earliest)
            && Latest.ValueEquals(other.Latest)
            && OldestSince.ValueEquals(other.OldestSince)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Code);
        hash.AddValue(Message);
        hash.AddValue(RequestId);
        hash.AddValue(Type);
        hash.AddValue(Valid);
        hash.AddValue(Products);
        hash.AddValue(Reason);
        hash.AddValue(DashboardUrl);
        hash.AddValue(Earliest);
        hash.AddValue(Latest);
        hash.AddValue(OldestSince);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
