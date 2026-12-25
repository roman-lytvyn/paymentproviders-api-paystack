using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeListTransactionResponseData
{
    [JsonProperty("history")]
    public List<DisputeHistoryArray>? History { get; set; }

    [JsonProperty("messages")]
    public List<DisputeMessagesArray>? Messages { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("last4")]
    public string? Last4 { get; set; }

    [JsonProperty("bin")]
    public string? Bin { get; set; }

    [JsonProperty("transaction_reference")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? TransactionReference { get; set; }

    [JsonProperty("merchant_transaction_reference")]
    public string? MerchantTransactionReference { get; set; }

    [JsonProperty("refund_amount")]
    public long? RefundAmount { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("resolution")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Resolution { get; set; }

    [JsonProperty("category")]
    public string? Category { get; set; }

    [JsonProperty("note")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Note { get; set; }

    [JsonProperty("attachments")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Attachments { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("transaction")]
    public DisputeListTransactionResponseDataTransaction? Transaction { get; set; }

    [JsonProperty("created_by")]
    public long? CreatedBy { get; set; }

    [JsonProperty("evidence")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Evidence { get; set; }

    [JsonProperty("resolvedAt")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? ResolvedAt { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("dueAt")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? DueAt { get; set; }
}
