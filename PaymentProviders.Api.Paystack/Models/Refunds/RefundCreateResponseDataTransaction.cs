using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class RefundCreateResponseDataTransaction
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("paid_at")]
    public string? PaidAt { get; set; }

    [JsonProperty("channel")]
    public string? Channel { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("authorization")]
    public RefundCreateResponseDataTransactionAuthorization? Authorization { get; set; }

    [JsonProperty("customer")]
    public RefundCreateResponseDataTransactionCustomer? Customer { get; set; }

    [JsonProperty("plan")]
    public Dictionary<string, object>? Plan { get; set; }

    [JsonProperty("subaccount")]
    public RefundCreateResponseDataTransactionSubaccount? Subaccount { get; set; }

    [JsonProperty("split")]
    public Dictionary<string, object>? Split { get; set; }

    [JsonProperty("order_id")]
    public object? OrderId { get; set; }

    [JsonProperty("paidAt")]
    public string? PaidAtValue { get; set; }

    [JsonProperty("pos_transaction_data")]
    public object? PosTransactionData { get; set; }

    [JsonProperty("source")]
    public object? Source { get; set; }

    [JsonProperty("fees_breakdown")]
    public object? FeesBreakdown { get; set; }
}
