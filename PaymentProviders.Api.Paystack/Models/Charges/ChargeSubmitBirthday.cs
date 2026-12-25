using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ChargeSubmitBirthday
{
    /// <summary>Customer's birthday in the format YYYY-MM-DD e.g 2016-09-21</summary>
    [JsonProperty("birthday")]
    public string? Birthday { get; set; }

    /// <summary>The reference of the ongoing transaction</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
