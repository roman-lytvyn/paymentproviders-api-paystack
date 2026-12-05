using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class SubaccountCreateResponseData
{
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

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

    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    [JsonProperty("percentage_charge")]
    public decimal? PercentageCharge { get; set; }

    [JsonProperty("settlement_bank")]
    public string? SettlementBank { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("bank")]
    public long? Bank { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("product")]
    public string? Product { get; set; }

    [JsonProperty("managed_by_integration")]
    public long? ManagedByIntegration { get; set; }

    [JsonProperty("subaccount_code")]
    public string? SubaccountCode { get; set; }

    [JsonProperty("is_verified")]
    public bool? IsVerified { get; set; }

    [JsonProperty("settlement_schedule")]
    public string? SettlementSchedule { get; set; }

    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("migrate")]
    public bool? Migrate { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }
}
