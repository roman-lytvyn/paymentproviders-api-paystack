using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferRecipientCreate
{
    /// <summary>Recipient Type</summary>
    /// <seealso cref="TransferRecipientCreateType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The recipient's name according to their account registration.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Recipient's bank account number</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Recipient's bank code. You can get the list of Bank Codes by calling the List Banks endpoint</summary>
    [JsonProperty("bank_code")]
    public string? BankCode { get; set; }

    /// <summary>A description for this recipient</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Currency for the account receiving the transfer</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>An authorization code from a previous transaction</summary>
    [JsonProperty("authorization_code")]
    public string? AuthorizationCode { get; set; }

    /// <summary>JSON object of custom data</summary>
    [JsonProperty("metadata")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Metadata { get; set; }
}
