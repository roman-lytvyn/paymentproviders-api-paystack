using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class SubaccountListItem
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("subaccount_code")]
    public string? SubaccountCode { get; set; }

    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("primary_contact_name")]
    public string? PrimaryContactName { get; set; }

    [JsonProperty("primary_contact_email")]
    public string? PrimaryContactEmail { get; set; }

    [JsonProperty("primary_contact_phone")]
    public string? PrimaryContactPhone { get; set; }

    [JsonProperty("metadata")]
    public string? Metadata { get; set; }

    [JsonProperty("percentage_charge")]
    public decimal? PercentageCharge { get; set; }

    [JsonProperty("settlement_bank")]
    public string? SettlementBank { get; set; }

    [JsonProperty("bank_id")]
    public long? BankId { get; set; }

    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("active")]
    public long? Active { get; set; }

    [JsonProperty("is_verified")]
    public bool? IsVerified { get; set; }
}
