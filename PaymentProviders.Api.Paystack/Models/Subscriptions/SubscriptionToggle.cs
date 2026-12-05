using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class SubscriptionToggle
{
    /// <summary>Subscription code</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>Email token</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }
}
