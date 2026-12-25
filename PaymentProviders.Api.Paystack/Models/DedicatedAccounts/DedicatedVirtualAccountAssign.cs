using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DedicatedVirtualAccountAssign
{
    /// <summary>Customer's email address</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Customer's first name</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Customer's last name</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Customer's phone name</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>The bank slug for preferred bank. To get a list of available banks, use the List Banks endpoint, passing <c>pay_with_bank_transfer=true</c> query parameter</summary>
    [JsonProperty("preferred_bank")]
    public string? PreferredBank { get; set; }

    /// <summary>The two letter code country</summary>
    /// <seealso cref="DedicatedVirtualAccountAssignCountry"/>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>Customer's account number</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Customer's Bank Verification Number</summary>
    [JsonProperty("bvn")]
    public string? Bvn { get; set; }

    /// <summary>Customer's bank code</summary>
    [JsonProperty("bank_code")]
    public string? BankCode { get; set; }

    /// <summary>Subaccount code of the account you want to split the transaction with</summary>
    [JsonProperty("subaccount")]
    public string? Subaccount { get; set; }

    /// <summary>Split code consisting of the lists of accounts you want to split the transaction with</summary>
    [JsonProperty("split_code")]
    public string? SplitCode { get; set; }
}
