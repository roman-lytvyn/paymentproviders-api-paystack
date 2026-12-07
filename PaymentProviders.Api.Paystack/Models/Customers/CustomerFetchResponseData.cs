using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerFetchResponseData
{
    [JsonProperty("transactions")]
    public List<dynamic>? Transactions { get; set; }

    [JsonProperty("subscriptions")]
    public List<dynamic>? Subscriptions { get; set; }

    [JsonProperty("authorizations")]
    public List<dynamic>? Authorizations { get; set; }

    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("phone")]
    public string? Phone { get; set; }

    [JsonProperty("metadata")]
    public CustomerFetchResponseDataMetadata? Metadata { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("customer_code")]
    public string? CustomerCode { get; set; }

    [JsonProperty("risk_action")]
    public string? RiskAction { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAtValue { get; set; }

    [JsonProperty("updated_at")]
    public string? UpdatedAtValue { get; set; }

    [JsonProperty("total_transactions")]
    public long? TotalTransactions { get; set; }

    [JsonProperty("total_transaction_value")]
    public List<dynamic>? TotalTransactionValue { get; set; }

    [JsonProperty("dedicated_account")]
    public dynamic? DedicatedAccount { get; set; }

    [JsonProperty("dedicated_accounts")]
    public List<dynamic>? DedicatedAccounts { get; set; }

    [JsonProperty("identified")]
    public bool? Identified { get; set; }

    [JsonProperty("identifications")]
    public dynamic? Identifications { get; set; }
}
