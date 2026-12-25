using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PaymentRequestFinalizeResponseDataDiscount
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }
}
