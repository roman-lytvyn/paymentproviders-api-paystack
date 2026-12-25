using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class TransactionListItemSource
{
    [JsonProperty("source")]
    public string? Source { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("identifier")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Identifier { get; set; }

    [JsonProperty("entry_point")]
    public string? EntryPoint { get; set; }
}
