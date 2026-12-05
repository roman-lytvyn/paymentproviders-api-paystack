using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class VirtualTerminalDestinationUnassign
{
    /// <summary>Array of destination targets to unassign</summary>
    [JsonProperty("targets")]
    public List<string>? Targets { get; set; }
}
