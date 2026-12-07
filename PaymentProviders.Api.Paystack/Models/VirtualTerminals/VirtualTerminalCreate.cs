using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class VirtualTerminalCreate
{
    /// <summary>The name of the virtual terminal</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Array of objects containing recipients for payment notifications for the Virtual Terminal.</summary>
    [JsonProperty("destinations")]
    public List<VirtualTerminalCreateDestinationsItem>? Destinations { get; set; }

    /// <summary>Split code to associate with the virtual terminal</summary>
    [JsonProperty("split_code")]
    public string? SplitCode { get; set; }

    /// <summary>Additional custom data as key-value pairs</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }
}
