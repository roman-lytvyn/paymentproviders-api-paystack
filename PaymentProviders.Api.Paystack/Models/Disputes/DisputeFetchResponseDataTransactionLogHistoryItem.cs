using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeFetchResponseDataTransactionLogHistoryItem
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("time")]
    public long? Time { get; set; }
}
