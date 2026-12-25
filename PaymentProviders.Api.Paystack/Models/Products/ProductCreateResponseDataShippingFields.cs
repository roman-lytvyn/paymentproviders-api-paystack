using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class ProductCreateResponseDataShippingFields
{
    [JsonProperty("delivery_note")]
    public string? DeliveryNote { get; set; }

    [JsonProperty("shipping_address")]
    public string? ShippingAddress { get; set; }

    [JsonProperty("shipping_fees", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? ShippingFees { get; set; }
}
