using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerAuthorizationVerifyResponseCustomer
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }
}
