using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ChargeSubmitPin
{
    /// <summary>Customer's PIN for the ongoing transaction</summary>
    [JsonProperty("pin")]
    public string? Pin { get; set; }

    /// <summary>Transaction reference that requires the PIN</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
