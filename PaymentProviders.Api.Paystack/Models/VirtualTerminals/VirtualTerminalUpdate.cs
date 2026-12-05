using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class VirtualTerminalUpdate
{
    /// <summary>Name of the virtual terminal</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
