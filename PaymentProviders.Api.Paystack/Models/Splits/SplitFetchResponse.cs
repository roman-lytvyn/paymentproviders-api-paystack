using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class SplitFetchResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public SplitFetchResponseData? Data { get; set; }
}
