using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferCreateResponseData
{
    [JsonProperty("transfersessionid", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Transfersessionid { get; set; }

    [JsonProperty("transfertrials", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Transfertrials { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("source")]
    public string? Source { get; set; }

    [JsonProperty("source_details")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? SourceDetails { get; set; }

    [JsonProperty("reason")]
    public string? Reason { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("failures")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Failures { get; set; }

    [JsonProperty("transfer_code")]
    public string? TransferCode { get; set; }

    [JsonProperty("titan_code")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? TitanCode { get; set; }

    [JsonProperty("transferred_at")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? TransferredAt { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("request")]
    public long? Request { get; set; }

    [JsonProperty("recipient")]
    public long? Recipient { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }
}
