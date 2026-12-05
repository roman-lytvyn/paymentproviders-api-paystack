using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CursorMeta
{
    [JsonProperty("next")]
    public string? Next { get; set; }

    [JsonProperty("previous")]
    public string? Previous { get; set; }

    [JsonProperty("perPage")]
    public long? PerPage { get; set; }
}
