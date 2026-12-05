using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TerminalSendEvent
{
    /// <summary>The type of event to push</summary>
    /// <seealso cref="TerminalSendEventType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The action the Terminal needs to perform. For the invoice type, the action can either be process or view. For the transaction type, the action can either be process or print.</summary>
    /// <seealso cref="TerminalSendEventAction"/>
    [JsonProperty("action")]
    public string? Action { get; set; }

    /// <summary>The parameters needed to perform the specified action</summary>
    [JsonProperty("data")]
    public TerminalSendEventData? Data { get; set; }
}
