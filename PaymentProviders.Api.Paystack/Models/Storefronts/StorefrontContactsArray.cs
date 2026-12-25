using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class StorefrontContactsArray
{
    [JsonProperty("value")]
    public string? Value { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("type_name")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? TypeName { get; set; }

    [JsonProperty("type")]
    public long? Type { get; set; }
}
