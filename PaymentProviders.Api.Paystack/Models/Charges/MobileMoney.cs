using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Details of the mobile service provider</summary>
public class MobileMoney
{
    /// <summary>Customer's phone number</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>The telco provider of customer's phone number. This can be fetched from the List Bank endpoint</summary>
    [JsonProperty("provider")]
    public string? Provider { get; set; }
}
