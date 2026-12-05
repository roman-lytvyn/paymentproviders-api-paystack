using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class OrderFetchProductResponseMeta
{
    [JsonProperty("quantity_sold")]
    public long? QuantitySold { get; set; }

    [JsonProperty("revenue")]
    public long? Revenue { get; set; }

    [JsonProperty("total")]
    public long? Total { get; set; }

    [JsonProperty("skipped")]
    public long? Skipped { get; set; }

    [JsonProperty("perPage")]
    public long? PerPage { get; set; }

    [JsonProperty("pageCount")]
    public long? PageCount { get; set; }
}
