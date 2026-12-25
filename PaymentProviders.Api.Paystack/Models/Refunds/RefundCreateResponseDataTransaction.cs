using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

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
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Plan { get; set; }

    [JsonProperty("subaccount")]
    public RefundCreateResponseDataTransactionSubaccount? Subaccount { get; set; }

    [JsonProperty("split")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Split { get; set; }

    [JsonProperty("order_id")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? OrderId { get; set; }

    [JsonProperty("paidAt")]
    public string? PaidAtValue { get; set; }

    [JsonProperty("pos_transaction_data")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? PosTransactionData { get; set; }

    [JsonProperty("source")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Source { get; set; }

    [JsonProperty("fees_breakdown")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? FeesBreakdown { get; set; }
}
