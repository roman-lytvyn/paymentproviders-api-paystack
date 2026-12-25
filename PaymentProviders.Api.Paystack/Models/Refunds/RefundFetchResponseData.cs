using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class RefundFetchResponseData
{
    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("transaction")]
    public long? Transaction { get; set; }

    [JsonProperty("dispute")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Dispute { get; set; }

    [JsonProperty("settlement")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Settlement { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("refunded_at")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? RefundedAt { get; set; }

    [JsonProperty("refunded_by")]
    public string? RefundedBy { get; set; }

    [JsonProperty("customer_note")]
    public string? CustomerNote { get; set; }

    [JsonProperty("merchant_note")]
    public string? MerchantNote { get; set; }

    [JsonProperty("deducted_amount")]
    public long? DeductedAmount { get; set; }

    [JsonProperty("fully_deducted")]
    public long? FullyDeducted { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("bank_reference")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? BankReference { get; set; }

    [JsonProperty("transaction_reference")]
    public string? TransactionReference { get; set; }

    [JsonProperty("reason")]
    public string? Reason { get; set; }

    [JsonProperty("customer")]
    public RefundFetchResponseDataCustomer? Customer { get; set; }

    [JsonProperty("refund_type")]
    public string? RefundType { get; set; }

    [JsonProperty("transaction_amount")]
    public long? TransactionAmount { get; set; }

    [JsonProperty("initiated_by")]
    public string? InitiatedBy { get; set; }

    [JsonProperty("refund_channel")]
    public string? RefundChannel { get; set; }

    [JsonProperty("session_id")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? SessionId { get; set; }

    [JsonProperty("collect_account_number")]
    public bool? CollectAccountNumber { get; set; }
}
