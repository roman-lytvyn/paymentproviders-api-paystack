using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerRiskAction
{
    /// <summary>The customer code from the response of the customer creation</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }

    /// <summary>This determines the fraud rules that should be applied to the customer</summary>
    /// <seealso cref="CustomerRiskActionRiskAction"/>
    [JsonProperty("risk_action")]
    public string? RiskAction { get; set; }
}
