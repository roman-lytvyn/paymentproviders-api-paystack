using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerFetchResponseDataMetadata
{
    [JsonProperty("calling_code")]
    public string? CallingCode { get; set; }
}
