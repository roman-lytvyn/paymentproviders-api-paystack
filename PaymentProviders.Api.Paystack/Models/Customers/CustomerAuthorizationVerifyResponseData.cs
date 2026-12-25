using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerAuthorizationVerifyResponseData
{
    [JsonProperty("authorization_code")]
    public string? AuthorizationCode { get; set; }

    [JsonProperty("channel")]
    public string? Channel { get; set; }

    [JsonProperty("bank")]
    public string? Bank { get; set; }

    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("customer")]
    public CustomerAuthorizationVerifyResponseCustomer? Customer { get; set; }
}
