using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferBase
{
    /// <summary>Amount to transfer in kobo if currency is NGN and pesewas if currency is GHS.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>The transfer recipient's code</summary>
    [JsonProperty("recipient")]
    public string? Recipient { get; set; }

    /// <summary>To ensure idempotency, you need to provide e a unique identifier for the request. The identifier should be a lowercase alphanumeric string with only -,_ symbols allowed.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>The reason or narration for the transfer.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
