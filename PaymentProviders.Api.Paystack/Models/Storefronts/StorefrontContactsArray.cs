using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class StorefrontContactsArray
{
    [JsonProperty("value")]
    public string? Value { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("type_name")]
    public dynamic? TypeName { get; set; }

    [JsonProperty("type")]
    public long? Type { get; set; }
}
