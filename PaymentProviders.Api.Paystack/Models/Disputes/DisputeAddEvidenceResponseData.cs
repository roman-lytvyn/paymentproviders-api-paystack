using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeAddEvidenceResponseData
{
    [JsonProperty("customer_email")]
    public string? CustomerEmail { get; set; }

    [JsonProperty("customer_name")]
    public string? CustomerName { get; set; }

    [JsonProperty("customer_phone")]
    public string? CustomerPhone { get; set; }

    [JsonProperty("service_details")]
    public string? ServiceDetails { get; set; }

    [JsonProperty("delivery_address")]
    public string? DeliveryAddress { get; set; }

    [JsonProperty("delivery_date")]
    public string? DeliveryDate { get; set; }

    [JsonProperty("dispute")]
    public long? Dispute { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }
}
