using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ChargeCheckPendingResponseDataCustomer
{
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

    [JsonProperty("risk_action")]
    public string? RiskAction { get; set; }
}
