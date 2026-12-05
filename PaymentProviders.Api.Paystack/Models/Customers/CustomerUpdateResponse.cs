using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerUpdateResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public CustomerUpdateResponseData? Data { get; set; }
}
