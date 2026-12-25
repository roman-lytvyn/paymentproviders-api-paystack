using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeMessagesArray
{
    [JsonProperty("sender")]
    public string? Sender { get; set; }

    [JsonProperty("body")]
    public string? Body { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }
}
