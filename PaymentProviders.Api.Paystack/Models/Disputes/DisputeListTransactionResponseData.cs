using System.Collections.Generic;
using Newtonsoft.Json;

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
    public dynamic? TransactionReference { get; set; }

    [JsonProperty("merchant_transaction_reference")]
    public string? MerchantTransactionReference { get; set; }

    [JsonProperty("refund_amount")]
    public long? RefundAmount { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("resolution")]
    public dynamic? Resolution { get; set; }

    [JsonProperty("category")]
    public string? Category { get; set; }

    [JsonProperty("note")]
    public dynamic? Note { get; set; }

    [JsonProperty("attachments")]
    public dynamic? Attachments { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("transaction")]
    public DisputeListTransactionResponseDataTransaction? Transaction { get; set; }

    [JsonProperty("created_by")]
    public long? CreatedBy { get; set; }

    [JsonProperty("evidence")]
    public dynamic? Evidence { get; set; }

    [JsonProperty("resolvedAt")]
    public dynamic? ResolvedAt { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("dueAt")]
    public dynamic? DueAt { get; set; }
}
