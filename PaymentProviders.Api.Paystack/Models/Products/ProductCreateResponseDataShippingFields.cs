using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ProductCreateResponseDataShippingFields
{
    [JsonProperty("delivery_note")]
    public string? DeliveryNote { get; set; }

    [JsonProperty("shipping_address")]
    public string? ShippingAddress { get; set; }

    [JsonProperty("shipping_fees")]
    public List<dynamic>? ShippingFees { get; set; }
}
