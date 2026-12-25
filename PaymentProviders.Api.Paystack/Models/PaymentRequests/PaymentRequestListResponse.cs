using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PaymentRequestListResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<PaymentRequestListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public PaymentRequestListResponseMeta? Meta { get; set; }
}
