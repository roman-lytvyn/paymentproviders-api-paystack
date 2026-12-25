using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class TransactionFetchResponseDataSource
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("source")]
    public string? Source { get; set; }

    [JsonProperty("identifier")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Identifier { get; set; }
}
