using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeFetchResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public DisputeFetchResponseData? Data { get; set; }
}
