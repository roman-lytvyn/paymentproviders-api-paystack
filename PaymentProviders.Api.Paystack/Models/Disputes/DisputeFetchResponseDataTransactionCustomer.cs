using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeFetchResponseDataTransactionCustomer
{
    [JsonProperty("international_format_phone")]
    public dynamic? InternationalFormatPhone { get; set; }
}
