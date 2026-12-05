using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class SubaccountUpdate
{
    /// <summary>Name of business for subaccount</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    /// <summary>Bank code for the bank. You can get the list of Bank Codes by calling the List Banks endpoint.</summary>
    [JsonProperty("settlement_bank")]
    public string? SettlementBank { get; set; }

    /// <summary>Bank account number</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Activate or deactivate a subaccount</summary>
    [JsonProperty("active")]
    public bool? Active { get; set; }

    /// <summary>Customer's phone number</summary>
    [JsonProperty("percentage_charge")]
    public decimal? PercentageCharge { get; set; }

    /// <summary>A description for this subaccount</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>A contact email for the subaccount</summary>
    [JsonProperty("primary_contact_email")]
    public string? PrimaryContactEmail { get; set; }

    /// <summary>The name of the contact person for this subaccount</summary>
    [JsonProperty("primary_contact_name")]
    public string? PrimaryContactName { get; set; }

    /// <summary>A phone number to call for this subaccount</summary>
    [JsonProperty("primary_contact_phone")]
    public string? PrimaryContactPhone { get; set; }

    /// <summary>Stringified JSON object of custom data</summary>
    [JsonProperty("metadata")]
    public string? Metadata { get; set; }
}
