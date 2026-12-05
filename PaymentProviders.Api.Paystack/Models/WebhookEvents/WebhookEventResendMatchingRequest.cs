using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class WebhookEventResendMatchingRequest
{
    [JsonProperty("filters")]
    public WebhookEventResendMatchingRequestFilters? Filters { get; set; }
}
