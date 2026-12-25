namespace PaymentProviders.Api.Paystack.Models;

/// <summary>This allows you specify how the transaction charge should be processed</summary>
public static class SplitCreateBearerType
{
    public const string Subaccount = "subaccount";

    public const string Account = "account";

    public const string AllProportional = "all-proportional";

    public const string All = "all";
}
