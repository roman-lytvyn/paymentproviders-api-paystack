using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeHistoryArray
{
    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("by")]
    public string? By { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }
}
