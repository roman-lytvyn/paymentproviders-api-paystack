using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransactionFetchResponseData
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
    public dynamic? ReceiptNumber { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("message")]
    public dynamic? Message { get; set; }

    [JsonProperty("gateway_response")]
    public string? GatewayResponse { get; set; }

    [JsonProperty("helpdesk_link")]
    public dynamic? HelpdeskLink { get; set; }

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
    public TransactionFetchResponseDataMetadata? Metadata { get; set; }

    [JsonProperty("log")]
    public TransactionFetchResponseDataLog? Log { get; set; }

    [JsonProperty("fees")]
    public long? Fees { get; set; }

    [JsonProperty("fees_split")]
    public long? FeesSplit { get; set; }

    [JsonProperty("authorization")]
    public TransactionFetchResponseDataAuthorization? Authorization { get; set; }

    [JsonProperty("customer")]
    public TransactionFetchResponseDataCustomer? Customer { get; set; }

    [JsonProperty("plan")]
    public Dictionary<string, dynamic>? Plan { get; set; }

    [JsonProperty("subaccount")]
    public Dictionary<string, dynamic>? Subaccount { get; set; }

    [JsonProperty("split")]
    public Dictionary<string, dynamic>? Split { get; set; }

    [JsonProperty("order_id")]
    public dynamic? OrderId { get; set; }

    [JsonProperty("paidAt")]
    public string? PaidAtValue { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAtValue { get; set; }

    [JsonProperty("requested_amount")]
    public long? RequestedAmount { get; set; }

    [JsonProperty("pos_transaction_data")]
    public dynamic? PosTransactionData { get; set; }

    [JsonProperty("source")]
    public TransactionFetchResponseDataSource? Source { get; set; }

    [JsonProperty("fees_breakdown")]
    public dynamic? FeesBreakdown { get; set; }

    [JsonProperty("connect")]
    public dynamic? Connect { get; set; }
}
