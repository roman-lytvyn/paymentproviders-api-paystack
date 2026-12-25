using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class BulkChargeFetchBulkBatchChargesResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<BulkChargeFetchBulkBatchChargesListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public BulkChargeFetchBulkBatchChargesResponseMeta? Meta { get; set; }
}
