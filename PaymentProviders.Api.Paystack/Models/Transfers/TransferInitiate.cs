using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Transfer initiation model</summary>
public class TransferInitiate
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

    /// <summary>The source of funds to send from</summary>
    [JsonProperty("source")]
    public string? Source { get; set; }

    /// <summary>Specify the currency of the transfer.</summary>
    /// <seealso cref="TransferInitiateCurrency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
