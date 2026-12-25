using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class StorefrontListResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<StorefrontListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public StorefrontListResponseMeta? Meta { get; set; }
}
