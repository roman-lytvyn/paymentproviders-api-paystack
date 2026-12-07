using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferListItem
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
    public dynamic? Failures { get; set; }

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
    public dynamic? SourceDetails { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("titan_code")]
    public dynamic? TitanCode { get; set; }

    [JsonProperty("transfer_code")]
    public string? TransferCode { get; set; }

    [JsonProperty("request")]
    public long? Request { get; set; }

    [JsonProperty("transferred_at")]
    public dynamic? TransferredAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("recipient")]
    public TransferListItemRecipient? Recipient { get; set; }

    [JsonProperty("session")]
    public TransferListItemSession? Session { get; set; }

    [JsonProperty("fee_charged")]
    public long? FeeCharged { get; set; }

    [JsonProperty("fees_breakdown")]
    public long? FeesBreakdown { get; set; }
}
