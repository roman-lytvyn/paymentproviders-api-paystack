using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferFeesBreakdownArray
{
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    [JsonProperty("formula")]
    public dynamic? Formula { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }
}
