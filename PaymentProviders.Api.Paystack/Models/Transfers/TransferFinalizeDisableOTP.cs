using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferFinalizeDisableOTP
{
    /// <summary>OTP sent to business phone to verify disabling OTP requirement</summary>
    [JsonProperty("otp")]
    public string? Otp { get; set; }
}
