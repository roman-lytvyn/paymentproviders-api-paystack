using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class SplitListResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<SplitListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public SplitListResponseMeta? Meta { get; set; }
}
