using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class SubaccountListResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<SubaccountListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public SubaccountListResponseMeta? Meta { get; set; }
}
