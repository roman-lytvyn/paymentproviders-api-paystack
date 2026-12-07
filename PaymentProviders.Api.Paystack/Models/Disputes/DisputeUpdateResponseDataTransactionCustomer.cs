using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeUpdateResponseDataTransactionCustomer
{
    [JsonProperty("international_format_phone")]
    public dynamic? InternationalFormatPhone { get; set; }
}
