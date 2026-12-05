using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerFetchMandateAuthorizationsResponseMeta
{
    [JsonProperty("per_page")]
    public long? PerPage { get; set; }

    [JsonProperty("next")]
    public string? Next { get; set; }

    [JsonProperty("count")]
    public long? Count { get; set; }

    [JsonProperty("total")]
    public long? Total { get; set; }
}
