using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class SubscriptionListResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<SubscriptionListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public SubscriptionListResponseMeta? Meta { get; set; }
}
