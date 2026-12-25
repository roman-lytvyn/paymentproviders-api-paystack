using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class BalanceFetchLedgerResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<BalanceFetchLedgerListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public BalanceFetchLedgerResponseMeta? Meta { get; set; }
}
