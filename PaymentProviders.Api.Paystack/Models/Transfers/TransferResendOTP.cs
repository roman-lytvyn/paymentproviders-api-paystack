using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferResendOTP
{
    /// <summary>The transfer code that requires an OTP validation</summary>
    [JsonProperty("transfer_code")]
    public string? TransferCode { get; set; }

    /// <summary>Specify the flag to indicate the purpose of the OTP</summary>
    /// <seealso cref="TransferResendOTPReason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
