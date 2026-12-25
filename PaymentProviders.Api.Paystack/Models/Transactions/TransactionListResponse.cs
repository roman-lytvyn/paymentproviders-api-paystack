using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransactionListResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<TransactionListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public TransactionListResponseMeta? Meta { get; set; }
}
