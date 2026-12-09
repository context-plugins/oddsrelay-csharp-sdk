using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

/// <summary>
/// <c>insufficient_tokens</c>: the request's price is above the account's balance. Nothing was served or spent. The message names the price, the balance and the reset, and two fixes: add filters, or (plans <c>pro</c> and <c>business</c>) talk to us about Enterprise at https://oddsrelay.io/contact, or (a custom plan) talk to us about raising your allowance at https://oddsrelay.io/contact, or (every other plan) upgrade. No <c>Retry-After</c>., <c>insufficient_tokens</c>: the request's price is above the account's balance. Nothing was served or spent. The message names the price, the balance and the reset, and two fixes: add filters, or (plan <c>business</c>) talk to us about Enterprise at https://oddsrelay.io/contact, or (a custom plan) talk to us about raising your allowance at https://oddsrelay.io/contact, or (every other plan) upgrade. No <c>Retry-After</c>., <c>insufficient_tokens</c>: the request's price is above the account's balance. Nothing was served or spent. The message names the price, the balance and the reset, and two fixes: add filters, or (plans <c>pro</c> and <c>business</c>) talk to us about Enterprise at https://oddsrelay.io/contact, or (a custom plan) talk to us about raising your allowance at https://oddsrelay.io/contact, or (every other plan) upgrade. No <c>Retry-After</c>.
/// </summary>
public record Error71
{
    [JsonPropertyName("code")]
    public string Code { get; } = "insufficient_tokens";

    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("request_id")]
    public required string RequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This request's price in tokens.
    /// </summary>
    [JsonPropertyName("cost")]
    public required int Cost { get; init; }

    /// <summary>
    /// Tokens left until <c>resets_at</c>.
    /// </summary>
    [JsonPropertyName("remaining")]
    public required int Remaining { get; init; }

    /// <summary>
    /// ISO-8601 UTC, whole seconds: when the pool resets; on a trial, the trial's end when that comes first.
    /// </summary>
    [JsonPropertyName("resets_at")]
    public required string ResetsAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("plan")]
    public required string? Plan { get; init; }

    [JsonPropertyName("rate_card")]
    public required string RateCard
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How to price a request for free.
    /// </summary>
    [JsonPropertyName("quote")]
    public required string Quote
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The account's billing page: where to upgrade, or on <c>pro</c> and <c>business</c> where to ask about Enterprise. Absent on a custom plan (any plan code but <c>free</c>, <c>trial</c>, <c>trial_outreach</c>, <c>starter</c>, <c>pro</c> and <c>business</c>): it has no self-serve upgrade.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("upgrade_url")]
    public string? UpgradeUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
