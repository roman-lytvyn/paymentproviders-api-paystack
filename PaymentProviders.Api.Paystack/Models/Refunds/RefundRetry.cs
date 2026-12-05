using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class RefundRetry
{
    /// <summary>An object that contains the customer’s account details for refund</summary>
    [JsonProperty("refund_account_details")]
    public RefundRetryAccountDetails? RefundAccountDetails { get; set; }
}
