namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Specify the flag to indicate the purpose of the OTP</summary>
public static class TransferResendOTPReason
{
    public const string DisableOtp = "disable_otp";

    public const string ResendOtp = "resend_otp";

    public const string Transfer = "transfer";
}
