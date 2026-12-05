using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerCreateResponseDataMetadata
{
    [JsonProperty("calling_code")]
    public string? CallingCode { get; set; }
}
