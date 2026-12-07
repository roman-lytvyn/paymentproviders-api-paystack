using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class WebhookEndpoint
{
    [JsonProperty("webhook_url_code")]
    public string? WebhookUrlCode { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("webhook_url")]
    public string? WebhookUrl { get; set; }

    [JsonProperty("enabled")]
    public bool? Enabled { get; set; }

    [JsonProperty("events")]
    public dynamic? Events { get; set; }

    [JsonProperty("event_count")]
    public long? EventCount { get; set; }
}
