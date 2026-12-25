using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferRecipientCreateResponseData
{
    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("metadata")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Metadata { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("recipient_code")]
    public string? RecipientCode { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("is_deleted")]
    public bool? IsDeleted { get; set; }

    [JsonProperty("isDeleted")]
    public bool? IsDeletedValue { get; set; }

    [JsonProperty("details")]
    public TransferRecipientCreateResponseDataDetails? Details { get; set; }
}
