using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class RefundListResponseMeta
{
    [JsonProperty("total")]
    public long? Total { get; set; }

    [JsonProperty("skipped")]
    public long? Skipped { get; set; }

    [JsonProperty("perPage")]
    public string? PerPage { get; set; }

    [JsonProperty("page")]
    public long? Page { get; set; }

    [JsonProperty("pageCount")]
    public long? PageCount { get; set; }

    [JsonProperty("failedRefundCount")]
    public long? FailedRefundCount { get; set; }
}
