using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerAuthorizationInitializeAddress
{
    /// <summary>The customer's street</summary>
    [JsonProperty("street")]
    public string? Street { get; set; }

    /// <summary>The customer's city</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>The customer's state</summary>
    [JsonProperty("state")]
    public string? State { get; set; }
}
