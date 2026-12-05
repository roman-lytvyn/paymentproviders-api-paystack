using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class OrderFetchProductResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<OrderFetchProductListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public OrderFetchProductResponseMeta? Meta { get; set; }
}
