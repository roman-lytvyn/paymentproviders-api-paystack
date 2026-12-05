using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>The USSD code for the provider to charge</summary>
public class USSD
{
    /// <summary>The three-digit USSD code.</summary>
    /// <seealso cref="USSDType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
