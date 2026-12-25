using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DedicatedVirtualAccountCreate
{
    /// <summary>The code for the previously created customer</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }

    /// <summary>The bank slug for preferred bank. To get a list of available banks, use the List Providers endpoint</summary>
    [JsonProperty("preferred_bank")]
    public string? PreferredBank { get; set; }

    /// <summary>Subaccount code of the account you want to split the transaction with</summary>
    [JsonProperty("subaccount")]
    public string? Subaccount { get; set; }

    /// <summary>Split code consisting of the lists of accounts you want to split the transaction with</summary>
    [JsonProperty("split_code")]
    public string? SplitCode { get; set; }
}
