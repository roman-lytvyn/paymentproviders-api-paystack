using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeEvidence
{
    /// <summary>Customer email</summary>
    [JsonProperty("customer_email")]
    public string? CustomerEmail { get; set; }

    /// <summary>Customer name</summary>
    [JsonProperty("customer_name")]
    public string? CustomerName { get; set; }

    /// <summary>Customer mobile number</summary>
    [JsonProperty("customer_phone")]
    public string? CustomerPhone { get; set; }

    /// <summary>Details of service offered</summary>
    [JsonProperty("service_details")]
    public string? ServiceDetails { get; set; }

    /// <summary>Delivery address</summary>
    [JsonProperty("delivery_address")]
    public string? DeliveryAddress { get; set; }

    /// <summary>ISO 8601 representation of delivery date (YYYY-MM-DD)</summary>
    [JsonProperty("delivery_date")]
    public string? DeliveryDate { get; set; }
}
