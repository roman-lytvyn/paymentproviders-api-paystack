using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferFeesBreakdownArray
{
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    [JsonProperty("formula")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Formula { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }
}
