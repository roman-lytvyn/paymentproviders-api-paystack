using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PlanListResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<PlanListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public PlanListResponseMeta? Meta { get; set; }
}
