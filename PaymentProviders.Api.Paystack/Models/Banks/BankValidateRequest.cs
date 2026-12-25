using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class BankValidateRequest
{
    /// <summary>Customer's first and last name registered with their bank</summary>
    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    /// <summary>Customer's account number</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>The type of the customer's account number</summary>
    /// <seealso cref="BankValidateRequestAccountType"/>
    [JsonProperty("account_type")]
    public string? AccountType { get; set; }

    /// <summary>The bank code of the customer’s bank. You can fetch the bank codes by using our List Banks endpoint</summary>
    [JsonProperty("bank_code")]
    public string? BankCode { get; set; }

    /// <summary>The two digit ISO code of the customer’s bank</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Customer’s mode of identity</summary>
    /// <seealso cref="BankValidateRequestDocumentType"/>
    [JsonProperty("document_type")]
    public string? DocumentType { get; set; }

    /// <summary>Customer’s mode of identity number</summary>
    [JsonProperty("document_number")]
    public string? DocumentNumber { get; set; }
}
