using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class RefundListResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<RefundListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public RefundListResponseMeta? Meta { get; set; }
}
