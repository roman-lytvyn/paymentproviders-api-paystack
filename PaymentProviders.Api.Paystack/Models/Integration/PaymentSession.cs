using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PaymentSession
{
    /// <summary>Time in seconds before a transaction becomes invalid</summary>
    [JsonProperty("timeout")]
    public long? Timeout { get; set; }
}
