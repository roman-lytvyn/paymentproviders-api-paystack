using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerValidate
{
    /// <summary>Customer's first name</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Customer's middle name</summary>
    [JsonProperty("middle_name")]
    public string? MiddleName { get; set; }

    /// <summary>Customer's last name</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Predefined types of identification.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Customer's identification number.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }

    /// <summary>Two-letter country code of identification issuer</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>Customer's Bank Verification Number</summary>
    [JsonProperty("bvn")]
    public string? Bvn { get; set; }

    /// <summary>You can get the list of bank codes by calling the List Banks endpoint (https://api.paystack.co/bank).</summary>
    [JsonProperty("bank_code")]
    public string? BankCode { get; set; }

    /// <summary>Customer's bank account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }
}
