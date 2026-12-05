using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferFinalize
{
    /// <summary>The transfer code you want to finalize</summary>
    [JsonProperty("transfer_code")]
    public string? TransferCode { get; set; }

    /// <summary>OTP sent to business phone to verify transfer</summary>
    [JsonProperty("otp")]
    public string? Otp { get; set; }
}
