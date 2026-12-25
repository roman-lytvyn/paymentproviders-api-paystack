using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class RefundCreateResponseDataTransactionCustomer
{
    [JsonProperty("international_format_phone")]
    public string? InternationalFormatPhone { get; set; }
}
