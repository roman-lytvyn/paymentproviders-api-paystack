using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ChargeSubmitOTP
{
    /// <summary>Customer's OTP for ongoing transaction</summary>
    [JsonProperty("otp")]
    public string? Otp { get; set; }

    /// <summary>The reference of the ongoing transaction</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
