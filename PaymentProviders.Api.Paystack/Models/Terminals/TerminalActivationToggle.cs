using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Model for activating and deactivating a debug Terminal</summary>
public class TerminalActivationToggle
{
    /// <summary>Device Serial Number</summary>
    [JsonProperty("serial_number")]
    public string? SerialNumber { get; set; }
}
