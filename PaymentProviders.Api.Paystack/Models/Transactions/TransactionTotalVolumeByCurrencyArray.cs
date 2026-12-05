using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransactionTotalVolumeByCurrencyArray
{
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }
}
