using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DedicatedNubanListResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<DedicatedNubanListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public DedicatedNubanListResponseMeta? Meta { get; set; }
}
