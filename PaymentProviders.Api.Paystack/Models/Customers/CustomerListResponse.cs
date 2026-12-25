using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerListResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<CustomerListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public CustomerListResponseMeta? Meta { get; set; }
}
