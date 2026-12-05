using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class WebhookPing
{
    [JsonProperty("ok")]
    public bool? Ok { get; set; }

    [JsonProperty("http_status")]
    public long? HttpStatus { get; set; }

    [JsonProperty("latency_ms")]
    public long? LatencyMs { get; set; }
}
