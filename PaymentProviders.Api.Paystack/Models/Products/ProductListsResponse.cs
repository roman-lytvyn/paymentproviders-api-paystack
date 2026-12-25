using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ProductListsResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<ProductListsListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public ProductListsResponseMeta? Meta { get; set; }
}
