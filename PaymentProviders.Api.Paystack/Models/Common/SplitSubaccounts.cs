using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class SplitSubaccounts
{
    /// <summary>Subaccount code of the customer or partner</summary>
    [JsonProperty("subaccount")]
    public string? Subaccount { get; set; }

    /// <summary>The percentage or flat quota of the customer or partner</summary>
    [JsonProperty("share")]
    public long? Share { get; set; }
}
