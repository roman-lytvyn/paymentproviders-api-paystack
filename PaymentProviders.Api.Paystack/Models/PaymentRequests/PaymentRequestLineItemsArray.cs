using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PaymentRequestLineItemsArray
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }
}
