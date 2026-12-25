using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class BalanceCheckResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<BalanceCheckListItem>? Data { get; set; }
}
