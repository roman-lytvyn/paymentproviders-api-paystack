using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>An object that contains the customer’s account details for refund</summary>
public class RefundRetryAccountDetails
{
    /// <summary>The currency of the customer's bank account. It should be the same as the currency the payment was made</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The customer's account number</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>The ID representing the customer's bank. You can get the list of bank IDs by calling the List Banks endpoint.</summary>
    [JsonProperty("bank_id")]
    public string? BankId { get; set; }
}
