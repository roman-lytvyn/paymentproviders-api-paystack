using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Details of the EFT provider</summary>
public class EFT
{
    /// <summary>The EFT provider</summary>
    [JsonProperty("provider")]
    public string? Provider { get; set; }
}
