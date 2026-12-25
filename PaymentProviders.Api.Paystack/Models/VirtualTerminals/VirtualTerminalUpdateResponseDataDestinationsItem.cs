using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class VirtualTerminalUpdateResponseDataDestinationsItem
{
    [JsonProperty("target")]
    public string? Target { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }
}
