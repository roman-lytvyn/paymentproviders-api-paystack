using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PaymentRequestTaxArray
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }
}
