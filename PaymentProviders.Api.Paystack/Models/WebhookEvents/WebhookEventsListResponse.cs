using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class WebhookEventsListResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<WebhookEventLog>? Data { get; set; }

    [JsonProperty("meta")]
    public CursorMeta? Meta { get; set; }
}
