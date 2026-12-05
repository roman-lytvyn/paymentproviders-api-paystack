using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class VirtualTerminalDestinationAssign
{
    /// <summary>Array of objects containing recipients for payment notifications for the Virtual Terminal.</summary>
    [JsonProperty("destinations")]
    public List<VirtualTerminalDestinationAssignDestinationsItem>? Destinations { get; set; }
}
