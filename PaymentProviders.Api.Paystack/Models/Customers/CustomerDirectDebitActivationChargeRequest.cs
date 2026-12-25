using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerDirectDebitActivationChargeRequest
{
    /// <summary>The authorization ID gotten from the initiation response</summary>
    [JsonProperty("authorization_id")]
    public long? AuthorizationId { get; set; }
}
