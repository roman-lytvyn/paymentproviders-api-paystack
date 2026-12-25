using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class WebhookResend
{
    [JsonProperty("count")]
    public long? Count { get; set; }

    [JsonProperty("failed")]
    public long? Failed { get; set; }

    [JsonProperty("failed_ids")]
    public List<string>? FailedIds { get; set; }

    [JsonProperty("skipped")]
    public long? Skipped { get; set; }

    [JsonProperty("batch_id")]
    public string? BatchId { get; set; }
}
