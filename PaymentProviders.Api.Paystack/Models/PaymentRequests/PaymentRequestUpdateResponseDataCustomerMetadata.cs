using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PaymentRequestUpdateResponseDataCustomerMetadata
{
    [JsonProperty("calling_code")]
    public string? CallingCode { get; set; }
}
