using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransactionFetchResponseDataSource
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("source")]
    public string? Source { get; set; }

    [JsonProperty("identifier")]
    public dynamic? Identifier { get; set; }
}
