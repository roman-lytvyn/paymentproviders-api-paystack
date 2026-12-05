using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerAuthorizationInitializeAccount
{
    /// <summary>The customer's account number</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>The code representing the customer's bank</summary>
    [JsonProperty("bank_code")]
    public string? BankCode { get; set; }
}
