using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PreauthorizationReleaseRequest
{
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
