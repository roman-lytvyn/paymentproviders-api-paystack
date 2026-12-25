using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DedicatedNubanListItemSplitConfig
{
    [JsonProperty("subaccount")]
    public string? Subaccount { get; set; }
}
