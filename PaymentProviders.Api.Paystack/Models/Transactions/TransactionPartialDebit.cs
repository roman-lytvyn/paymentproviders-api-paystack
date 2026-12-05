using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransactionPartialDebit
{
    /// <summary>Customer's email address</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Specified in the lowest denomination of your currency</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Valid authorization code to charge</summary>
    [JsonProperty("authorization_code")]
    public string? AuthorizationCode { get; set; }

    /// <summary>List of all support currencies</summary>
    /// <seealso cref="Currency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Minimum amount to charge</summary>
    [JsonProperty("at_least")]
    public string? AtLeast { get; set; }

    /// <summary>Unique transaction reference. Only -, ., = and alphanumeric characters allowed.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
