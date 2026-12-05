using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransactionPendingTransfersByCurrencyArray
{
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }
}
