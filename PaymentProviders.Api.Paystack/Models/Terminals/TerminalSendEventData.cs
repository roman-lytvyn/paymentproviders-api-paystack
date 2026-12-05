using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>The parameters needed to perform the specified action</summary>
public class TerminalSendEventData
{
    /// <summary>The invoice or transaction ID you want to push to the Terminal</summary>
    [JsonProperty("id")]
    public long? Id { get; set; }

    /// <summary>The offline_reference from the Payment Request response</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
