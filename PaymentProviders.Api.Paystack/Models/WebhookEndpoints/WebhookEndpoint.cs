using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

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
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Events { get; set; }

    [JsonProperty("event_count")]
    public long? EventCount { get; set; }
}
