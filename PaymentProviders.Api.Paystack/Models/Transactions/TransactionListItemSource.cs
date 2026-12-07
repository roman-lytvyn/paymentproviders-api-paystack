using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransactionListItemSource
{
    [JsonProperty("source")]
    public string? Source { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("identifier")]
    public dynamic? Identifier { get; set; }

    [JsonProperty("entry_point")]
    public string? EntryPoint { get; set; }
}
