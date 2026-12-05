using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class SplitSubaccountsArray
{
    [JsonProperty("subaccount")]
    public SplitSubaccountsArraySubaccount? Subaccount { get; set; }

    [JsonProperty("share")]
    public long? Share { get; set; }
}
