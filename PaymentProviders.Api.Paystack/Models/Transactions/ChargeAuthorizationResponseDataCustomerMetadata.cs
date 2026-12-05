using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ChargeAuthorizationResponseDataCustomerMetadata
{
    [JsonProperty("calling_code")]
    public string? CallingCode { get; set; }
}
