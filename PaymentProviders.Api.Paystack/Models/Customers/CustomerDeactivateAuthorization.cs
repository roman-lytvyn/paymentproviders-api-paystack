using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerDeactivateAuthorization
{
    /// <summary>Authorization code to be deactivated</summary>
    [JsonProperty("authorization_code")]
    public string? AuthorizationCode { get; set; }
}
