using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerAuthorizationVerifyResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public CustomerAuthorizationVerifyResponseData? Data { get; set; }
}
