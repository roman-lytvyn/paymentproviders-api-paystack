using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeListTransactionResponseDataTransactionCustomer
{
    [JsonProperty("international_format_phone")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? InternationalFormatPhone { get; set; }
}
