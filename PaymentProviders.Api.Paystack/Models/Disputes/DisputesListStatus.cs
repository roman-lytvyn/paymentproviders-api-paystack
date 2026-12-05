namespace PaymentProviders.Api.Paystack.Models;

public static class DisputesListStatus
{
    public const string AwaitingMerchantFeedback = "awaiting-merchant-feedback";

    public const string AwaitingBankFeedback = "awaiting-bank-feedback";

    public const string Pending = "pending";

    public const string Resolved = "resolved";
}
