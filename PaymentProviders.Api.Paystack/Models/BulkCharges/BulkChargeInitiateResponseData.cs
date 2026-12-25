using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class BulkChargeInitiateResponseData
{
    [JsonProperty("batch_code")]
    public string? BatchCode { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("total_charges")]
    public long? TotalCharges { get; set; }

    [JsonProperty("pending_charges")]
    public long? PendingCharges { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }
}
