using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferRecipientListResponseMeta
{
    [JsonProperty("total")]
    public long? Total { get; set; }

    [JsonProperty("skipped")]
    public long? Skipped { get; set; }

    [JsonProperty("perPage")]
    public long? PerPage { get; set; }

    [JsonProperty("page")]
    public long? Page { get; set; }

    [JsonProperty("pageCount")]
    public long? PageCount { get; set; }
}
