using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeResolveResponseDataMessage
{
    [JsonProperty("dispute")]
    public long? Dispute { get; set; }

    [JsonProperty("sender")]
    public string? Sender { get; set; }

    [JsonProperty("body")]
    public string? Body { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }
}
