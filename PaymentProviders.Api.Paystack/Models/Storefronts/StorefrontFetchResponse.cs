using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class StorefrontFetchResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public StorefrontFetchResponseData? Data { get; set; }

    [JsonProperty("meta")]
    public StorefrontFetchResponseMeta? Meta { get; set; }
}
