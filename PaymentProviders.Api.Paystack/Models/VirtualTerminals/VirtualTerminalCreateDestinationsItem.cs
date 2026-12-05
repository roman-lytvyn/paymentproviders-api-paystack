using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class VirtualTerminalCreateDestinationsItem
{
    /// <summary>The WhatsApp number to receive payment notifications</summary>
    [JsonProperty("target")]
    public string? Target { get; set; }

    /// <summary>The name of the associated WhatsApp number</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
