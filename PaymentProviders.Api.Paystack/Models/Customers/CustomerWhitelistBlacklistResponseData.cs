using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerWhitelistBlacklistResponseData
{
    [JsonProperty("transactions", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Transactions { get; set; }

    [JsonProperty("subscriptions", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Subscriptions { get; set; }

    [JsonProperty("authorizations", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Authorizations { get; set; }

    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("phone")]
    public string? Phone { get; set; }

    [JsonProperty("metadata")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Metadata { get; set; }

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

    [JsonProperty("identified")]
    public bool? Identified { get; set; }

    [JsonProperty("identifications")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Identifications { get; set; }
}
