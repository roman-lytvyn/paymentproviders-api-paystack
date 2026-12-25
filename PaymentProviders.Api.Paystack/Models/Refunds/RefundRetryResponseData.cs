using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class RefundRetryResponseData
{
    [JsonProperty("integration")]
    public decimal? Integration { get; set; }

    [JsonProperty("transaction")]
    public decimal? Transaction { get; set; }

    [JsonProperty("dispute")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Dispute { get; set; }

    [JsonProperty("settlement")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Settlement { get; set; }

    [JsonProperty("id")]
    public decimal? Id { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("refunded_at")]
    public string? RefundedAt { get; set; }

    [JsonProperty("expected_at")]
    public string? ExpectedAt { get; set; }

    [JsonProperty("channel")]
    public string? Channel { get; set; }

    [JsonProperty("refunded_by")]
    public string? RefundedBy { get; set; }

    [JsonProperty("customer_note")]
    public string? CustomerNote { get; set; }

    [JsonProperty("merchant_note")]
    public string? MerchantNote { get; set; }

    [JsonProperty("deducted_amount")]
    public decimal? DeductedAmount { get; set; }

    [JsonProperty("fully_deducted")]
    public bool? FullyDeducted { get; set; }

    [JsonProperty("bank_reference")]
    public string? BankReference { get; set; }

    [JsonProperty("reason")]
    public string? Reason { get; set; }

    [JsonProperty("customer")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Customer { get; set; }

    [JsonProperty("initiated_by")]
    public string? InitiatedBy { get; set; }

    [JsonProperty("reversed_at")]
    public string? ReversedAt { get; set; }

    [JsonProperty("session_id")]
    public string? SessionId { get; set; }
}
