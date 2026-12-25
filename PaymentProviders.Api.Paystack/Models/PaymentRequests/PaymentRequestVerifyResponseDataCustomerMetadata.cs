using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PaymentRequestVerifyResponseDataCustomerMetadata
{
    [JsonProperty("calling_code")]
    public string? CallingCode { get; set; }
}
