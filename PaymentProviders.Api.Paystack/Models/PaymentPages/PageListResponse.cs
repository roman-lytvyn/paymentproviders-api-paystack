using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PageListResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<PageListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public PageListResponseMeta? Meta { get; set; }
}
