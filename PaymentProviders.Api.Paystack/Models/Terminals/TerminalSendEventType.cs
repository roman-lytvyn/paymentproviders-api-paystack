namespace PaymentProviders.Api.Paystack.Models;

/// <summary>The type of event to push</summary>
public static class TerminalSendEventType
{
    public const string Invoice = "invoice";

    public const string Transaction = "transaction";
}
