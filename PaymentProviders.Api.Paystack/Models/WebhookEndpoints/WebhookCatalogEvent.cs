using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class WebhookCatalogEvent
{
    [JsonProperty("event_name")]
    public string? EventName { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }
}
