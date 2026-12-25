using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class BulkChargeListItem
{
    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("batch_code")]
    public string? BatchCode { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("easy_cron_id")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? EasyCronId { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }
}
