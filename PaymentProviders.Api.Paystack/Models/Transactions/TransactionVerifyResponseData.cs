using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransactionVerifyResponseData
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
    public string? ReceiptNumber { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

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
    public dynamic? Metadata { get; set; }

    [JsonProperty("log")]
    public TransactionVerifyResponseDataLog? Log { get; set; }

    [JsonProperty("fees")]
    public long? Fees { get; set; }

    [JsonProperty("fees_split")]
    public dynamic? FeesSplit { get; set; }

    [JsonProperty("authorization")]
    public TransactionVerifyResponseDataAuthorization? Authorization { get; set; }

    [JsonProperty("customer")]
    public TransactionVerifyResponseDataCustomer? Customer { get; set; }

    [JsonProperty("plan")]
    public string? Plan { get; set; }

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
    public dynamic? Source { get; set; }

    [JsonProperty("fees_breakdown")]
    public dynamic? FeesBreakdown { get; set; }

    [JsonProperty("connect")]
    public dynamic? Connect { get; set; }

    [JsonProperty("transaction_date")]
    public string? TransactionDate { get; set; }

    [JsonProperty("plan_object")]
    public TransactionVerifyResponseDataPlanObject? PlanObject { get; set; }

    [JsonProperty("subaccount")]
    public Dictionary<string, dynamic>? Subaccount { get; set; }
}
