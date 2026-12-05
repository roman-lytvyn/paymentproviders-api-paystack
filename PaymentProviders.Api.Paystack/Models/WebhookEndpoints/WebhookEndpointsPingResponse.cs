using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class WebhookEndpointsPingResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public WebhookPing? Data { get; set; }
}
