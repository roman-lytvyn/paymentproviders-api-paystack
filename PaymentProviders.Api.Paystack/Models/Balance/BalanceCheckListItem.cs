using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class BalanceCheckListItem
{
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("balance")]
    public long? Balance { get; set; }
}
