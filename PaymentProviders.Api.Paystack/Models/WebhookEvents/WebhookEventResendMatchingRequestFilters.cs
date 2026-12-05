using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class WebhookEventResendMatchingRequestFilters
{
    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("category")]
    public string? Category { get; set; }

    [JsonProperty("event_type")]
    public string? EventType { get; set; }

    [JsonProperty("from")]
    public string? From { get; set; }

    [JsonProperty("to")]
    public string? To { get; set; }
}
