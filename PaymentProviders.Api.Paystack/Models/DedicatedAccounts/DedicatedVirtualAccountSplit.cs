using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DedicatedVirtualAccountSplit
{
    /// <summary>Valid Dedicated virtual account</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Subaccount code of the account you want to split the transaction with</summary>
    [JsonProperty("subaccount")]
    public string? Subaccount { get; set; }

    /// <summary>Split code consisting of the lists of accounts you want to split the transaction with</summary>
    [JsonProperty("split_code")]
    public string? SplitCode { get; set; }
}
