namespace PaymentProviders.Api.Paystack.Models;

/// <summary>The type of payment page to create. Defaults to <c>payment</c> if no type is specified.</summary>
public static class PageCreateType
{
    public const string Payment = "payment";

    public const string Subscription = "subscription";

    public const string Product = "product";

    public const string Plan = "plan";
}
