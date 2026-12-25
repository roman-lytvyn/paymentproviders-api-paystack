using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TerminalUpate
{
    /// <summary>The new name for the Terminal</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The new address for the Terminal</summary>
    [JsonProperty("address")]
    public string? Address { get; set; }
}
