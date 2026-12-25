using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Initialize a transaction</summary>
public class TransactionInitialize
{
    /// <summary>Customer's email address</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Amount should be in smallest denomination of the currency.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>List of all support currencies</summary>
    /// <seealso cref="Currency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Unique transaction reference. Only -, ., = and alphanumeric characters allowed.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>An array of payment channels to control what channels you want to make available to the user to make a payment with</summary>
    /// <seealso cref="TransactionInitializeChannels"/>
    [JsonProperty("channels")]
    public List<string>? Channels { get; set; }

    /// <summary>Fully qualified url, e.g. https://example.com/ to redirect your customers to after a successful payment. Use this to override the callback url provided on the dashboard for this transaction</summary>
    [JsonProperty("callback_url")]
    public string? CallbackUrl { get; set; }

    /// <summary>If transaction is to create a subscription to a predefined plan, provide plan code here. This would invalidate the value provided in amount</summary>
    [JsonProperty("plan")]
    public string? Plan { get; set; }

    /// <summary>Number of times to charge customer during subscription to plan</summary>
    [JsonProperty("invoice_limit")]
    public long? InvoiceLimit { get; set; }

    /// <summary>The split code of the transaction split</summary>
    [JsonProperty("split_code")]
    public string? SplitCode { get; set; }

    /// <summary>Split configuration for transactions</summary>
    [JsonProperty("split")]
    public SplitCreate? Split { get; set; }

    /// <summary>The code for the subaccount that owns the payment</summary>
    [JsonProperty("subaccount")]
    public string? Subaccount { get; set; }

    /// <summary>A flat fee to charge the subaccount for a transaction. This overrides the split percentage set when the subaccount was created</summary>
    [JsonProperty("transaction_charge")]
    public string? TransactionCharge { get; set; }

    /// <summary>The bearer of the transaction charge</summary>
    /// <seealso cref="TransactionInitializeBearer"/>
    [JsonProperty("bearer")]
    public string? Bearer { get; set; }

    /// <summary>Used to replace the email address shown on the Checkout</summary>
    [JsonProperty("label")]
    public string? Label { get; set; }

    /// <summary>JSON object of custom data</summary>
    [JsonProperty("metadata")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Metadata { get; set; }
}
