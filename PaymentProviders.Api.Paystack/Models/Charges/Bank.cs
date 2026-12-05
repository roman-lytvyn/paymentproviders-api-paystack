using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>The bank object if charging a bank account</summary>
public class Bank
{
    /// <summary>Customer's bank code</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>Customer's account number</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }
}
