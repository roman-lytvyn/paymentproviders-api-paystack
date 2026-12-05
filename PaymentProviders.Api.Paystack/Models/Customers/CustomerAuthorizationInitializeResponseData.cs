using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerAuthorizationInitializeResponseData
{
    [JsonProperty("redirect_url")]
    public string? RedirectUrl { get; set; }

    [JsonProperty("access_code")]
    public string? AccessCode { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
