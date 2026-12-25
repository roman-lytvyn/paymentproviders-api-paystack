using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class WebhookEndpointCreateRequest
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }

    [JsonProperty("events")]
    public List<string>? Events { get; set; }

    [JsonProperty("enabled")]
    public bool? Enabled { get; set; }
}
