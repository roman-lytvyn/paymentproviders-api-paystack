using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PlanCreateResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public PlanCreateResponseData? Data { get; set; }
}
