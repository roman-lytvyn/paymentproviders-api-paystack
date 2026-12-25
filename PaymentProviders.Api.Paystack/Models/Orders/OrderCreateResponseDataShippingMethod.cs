using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class OrderCreateResponseDataShippingMethod
{
    [JsonProperty("region")]
    public string? Region { get; set; }

    [JsonProperty("fee")]
    public long? Fee { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
