using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ApplePayParam
{
    /// <summary>The domain or subdomain for your application</summary>
    [JsonProperty("domainName")]
    public string? DomainName { get; set; }
}
