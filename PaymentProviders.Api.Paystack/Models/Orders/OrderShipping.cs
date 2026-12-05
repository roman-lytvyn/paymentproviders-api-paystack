using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>The shipping details of the order</summary>
public class OrderShipping
{
    /// <summary>The address of for the delivery</summary>
    [JsonProperty("street_line")]
    public string? StreetLine { get; set; }

    /// <summary>The city of the delivery address</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>The state of the delivery address</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>The country of the delivery address</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>The cost of delivery</summary>
    [JsonProperty("shipping_fee")]
    public long? ShippingFee { get; set; }

    /// <summary>Extra details to be aware of for the delivery</summary>
    [JsonProperty("delivery_note")]
    public string? DeliveryNote { get; set; }
}
