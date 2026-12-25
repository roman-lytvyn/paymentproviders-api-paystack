using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerFetchMandateAuthorizationsResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<CustomerFetchMandateAuthorizationsResponseData>? Data { get; set; }

    [JsonProperty("meta")]
    public CustomerFetchMandateAuthorizationsResponseMeta? Meta { get; set; }
}
