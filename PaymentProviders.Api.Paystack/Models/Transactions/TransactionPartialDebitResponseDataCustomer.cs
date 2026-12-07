using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransactionPartialDebitResponseDataCustomer
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("customer_code")]
    public string? CustomerCode { get; set; }

    [JsonProperty("phone")]
    public string? Phone { get; set; }

    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    [JsonProperty("risk_action")]
    public string? RiskAction { get; set; }

    [JsonProperty("international_format_phone")]
    public string? InternationalFormatPhone { get; set; }
}
