using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransactionChargeAuthorization
{
    /// <summary>Customer's email address</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Amount in the lower denomination of your currency</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Valid authorization code to charge</summary>
    [JsonProperty("authorization_code")]
    public string? AuthorizationCode { get; set; }

    /// <summary>Unique transaction reference. Only -, ., = and alphanumeric characters allowed.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>List of all support currencies</summary>
    /// <seealso cref="Currency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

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
    /// <seealso cref="TransactionChargeAuthorizationBearer"/>
    [JsonProperty("bearer")]
    public string? Bearer { get; set; }

    /// <summary>Stringified JSON object of custom data</summary>
    [JsonProperty("metadata")]
    public string? Metadata { get; set; }

    /// <summary>If you are making a scheduled charge call, it is a good idea to queue them so the processing system does not get overloaded causing transaction processing errors.</summary>
    [JsonProperty("queue")]
    public bool? Queue { get; set; }
}
