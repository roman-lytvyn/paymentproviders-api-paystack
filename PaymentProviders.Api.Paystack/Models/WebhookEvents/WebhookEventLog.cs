using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class WebhookEventLog
{
    [JsonProperty("_id")]
    public string? Id { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("category")]
    public string? Category { get; set; }

    [JsonProperty("event_name")]
    public string? EventName { get; set; }

    [JsonProperty("category_row_id")]
    public long? CategoryRowId { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("status_detail")]
    public string? StatusDetail { get; set; }

    [JsonProperty("response_code")]
    public long? ResponseCode { get; set; }

    [JsonProperty("trial_count")]
    public long? TrialCount { get; set; }

    [JsonProperty("webhook_url")]
    public string? WebhookUrl { get; set; }

    [JsonProperty("webhook_url_code")]
    public string? WebhookUrlCode { get; set; }

    [JsonProperty("event_payload")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? EventPayload { get; set; }

    [JsonProperty("merchant_response_body")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? MerchantResponseBody { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }
}
