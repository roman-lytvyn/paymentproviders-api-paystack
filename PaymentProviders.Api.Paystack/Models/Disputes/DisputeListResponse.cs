using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeListResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<DisputeListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public DisputeListResponseMeta? Meta { get; set; }
}
