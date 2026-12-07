using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class RefundCreateResponseDataTransactionSubaccount
{
    [JsonProperty("currency")]
    public dynamic? Currency { get; set; }
}
