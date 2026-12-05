using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DedicatedVirtualAccountRemoveSplit
{
    /// <summary>Valid Dedicated virtual account</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }
}
