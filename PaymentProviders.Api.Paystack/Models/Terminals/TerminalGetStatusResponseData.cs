using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TerminalGetStatusResponseData
{
    [JsonProperty("online")]
    public bool? Online { get; set; }

    [JsonProperty("available")]
    public bool? Available { get; set; }
}
