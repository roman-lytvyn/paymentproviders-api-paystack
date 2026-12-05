using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DedicatedNubanCreateResponseDataBank
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("slug")]
    public string? Slug { get; set; }
}
