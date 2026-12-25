using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ChargeSubmitPhone
{
    /// <summary>Customer's mobile number</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>The reference of the ongoing transaction</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
