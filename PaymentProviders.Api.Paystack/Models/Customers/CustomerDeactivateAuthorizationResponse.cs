using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerDeactivateAuthorizationResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }
}
