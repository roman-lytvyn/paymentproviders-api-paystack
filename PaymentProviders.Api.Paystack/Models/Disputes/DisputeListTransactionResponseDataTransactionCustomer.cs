using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeListTransactionResponseDataTransactionCustomer
{
    [JsonProperty("international_format_phone")]
    public object? InternationalFormatPhone { get; set; }
}
