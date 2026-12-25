using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CapitecPayStatus
{
    [JsonProperty("status")]
    public string? Status { get; set; }
}
