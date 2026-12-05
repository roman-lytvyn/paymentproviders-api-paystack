using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class BulkChargeListResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<BulkChargeListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public BulkChargeListResponseMeta? Meta { get; set; }
}
