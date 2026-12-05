using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeListTransactionResponseDataTransaction
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("receipt_number")]
    public long? ReceiptNumber { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("message")]
    public object? Message { get; set; }

    [JsonProperty("gateway_response")]
    public string? GatewayResponse { get; set; }

    [JsonProperty("paid_at")]
    public string? PaidAt { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    [JsonProperty("channel")]
    public string? Channel { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("ip_address")]
    public string? IpAddress { get; set; }

    [JsonProperty("metadata")]
    public DisputeListTransactionResponseDataTransactionMetadata? Metadata { get; set; }

    [JsonProperty("log")]
    public DisputeListTransactionResponseDataTransactionLog? Log { get; set; }

    [JsonProperty("fees")]
    public long? Fees { get; set; }

    [JsonProperty("fees_split")]
    public long? FeesSplit { get; set; }

    [JsonProperty("authorization")]
    public DisputeListTransactionResponseDataTransactionAuthorization? Authorization { get; set; }

    [JsonProperty("customer")]
    public DisputeListTransactionResponseDataTransactionCustomer? Customer { get; set; }

    [JsonProperty("plan")]
    public Dictionary<string, object>? Plan { get; set; }

    [JsonProperty("subaccount")]
    public Dictionary<string, object>? Subaccount { get; set; }

    [JsonProperty("split")]
    public Dictionary<string, object>? Split { get; set; }

    [JsonProperty("order_id")]
    public object? OrderId { get; set; }

    [JsonProperty("paidAt")]
    public string? PaidAtValue { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAtValue { get; set; }

    [JsonProperty("requested_amount")]
    public long? RequestedAmount { get; set; }

    [JsonProperty("pos_transaction_data")]
    public object? PosTransactionData { get; set; }

    [JsonProperty("source")]
    public object? Source { get; set; }

    [JsonProperty("fees_breakdown")]
    public object? FeesBreakdown { get; set; }

    [JsonProperty("connect")]
    public Dictionary<string, object>? Connect { get; set; }
}
