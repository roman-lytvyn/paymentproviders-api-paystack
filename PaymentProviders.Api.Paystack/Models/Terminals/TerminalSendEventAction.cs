namespace PaymentProviders.Api.Paystack.Models;

/// <summary>The action the Terminal needs to perform. For the invoice type, the action can either be process or view. For the transaction type, the action can either be process or print.</summary>
public static class TerminalSendEventAction
{
    public const string Process = "process";

    public const string View = "view";

    public const string Print = "print";
}
