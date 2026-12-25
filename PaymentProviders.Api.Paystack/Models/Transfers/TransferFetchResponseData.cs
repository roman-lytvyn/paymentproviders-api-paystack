using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferFetchResponseData
{
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("failures")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Failures { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("reason")]
    public string? Reason { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("source")]
    public string? Source { get; set; }

    [JsonProperty("source_details")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? SourceDetails { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("titan_code")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? TitanCode { get; set; }

    [JsonProperty("transfer_code")]
    public string? TransferCode { get; set; }

    [JsonProperty("request")]
    public long? Request { get; set; }

    [JsonProperty("transferred_at")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? TransferredAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("recipient")]
    public TransferFetchResponseDataRecipient? Recipient { get; set; }

    [JsonProperty("session")]
    public TransferFetchResponseDataSession? Session { get; set; }

    [JsonProperty("fee_charged")]
    public long? FeeCharged { get; set; }

    [JsonProperty("fees_breakdown")]
    public List<TransferFeesBreakdownArray>? FeesBreakdown { get; set; }

    [JsonProperty("gateway_response")]
    public string? GatewayResponse { get; set; }
}
