using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferCreateResponseData
{
    [JsonProperty("transfersessionid")]
    public List<dynamic>? Transfersessionid { get; set; }

    [JsonProperty("transfertrials")]
    public List<dynamic>? Transfertrials { get; set; }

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
    public dynamic? SourceDetails { get; set; }

    [JsonProperty("reason")]
    public string? Reason { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("failures")]
    public dynamic? Failures { get; set; }

    [JsonProperty("transfer_code")]
    public string? TransferCode { get; set; }

    [JsonProperty("titan_code")]
    public dynamic? TitanCode { get; set; }

    [JsonProperty("transferred_at")]
    public dynamic? TransferredAt { get; set; }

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
