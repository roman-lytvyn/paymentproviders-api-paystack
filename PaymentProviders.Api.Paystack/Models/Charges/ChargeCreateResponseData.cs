using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class ChargeCreateResponseData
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
    [JsonConverter(typeof(FlexibleStringConverter))]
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
    public ChargeCreateResponseDataMetadata? Metadata { get; set; }

    [JsonProperty("log")]
    public ChargeCreateResponseDataLog? Log { get; set; }

    [JsonProperty("fees")]
    public long? Fees { get; set; }

    [JsonProperty("fees_split")]
    public long? FeesSplit { get; set; }

    [JsonProperty("authorization")]
    public ChargeCreateResponseDataAuthorization? Authorization { get; set; }

    [JsonProperty("customer")]
    public ChargeCreateResponseDataCustomer? Customer { get; set; }

    [JsonProperty("plan")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Plan { get; set; }

    [JsonProperty("split")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Split { get; set; }

    [JsonProperty("order_id")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? OrderId { get; set; }

    [JsonProperty("paidAt")]
    public string? PaidAtValue { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAtValue { get; set; }

    [JsonProperty("requested_amount")]
    public long? RequestedAmount { get; set; }

    [JsonProperty("pos_transaction_data")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? PosTransactionData { get; set; }

    [JsonProperty("source")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Source { get; set; }

    [JsonProperty("fees_breakdown")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? FeesBreakdown { get; set; }

    [JsonProperty("connect")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Connect { get; set; }

    [JsonProperty("transaction_date")]
    public string? TransactionDate { get; set; }

    [JsonProperty("plan_object")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? PlanObject { get; set; }

    [JsonProperty("subaccount")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Subaccount { get; set; }
}
