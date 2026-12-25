using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class RefundCreateResponseDataTransactionSubaccount
{
    [JsonProperty("currency")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Currency { get; set; }
}
