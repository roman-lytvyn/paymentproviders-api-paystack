using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class Preauthorization
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("fees")]
    public long? Fees { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    [JsonProperty("captured_at")]
    public string? CapturedAt { get; set; }

    [JsonProperty("released_at")]
    public string? ReleasedAt { get; set; }

    [JsonProperty("expiry_date")]
    public string? ExpiryDate { get; set; }

    [JsonProperty("transaction_id")]
    public long? TransactionId { get; set; }

    [JsonProperty("gateway_response")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? GatewayResponse { get; set; }

    [JsonProperty("metadata")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Metadata { get; set; }

    [JsonProperty("authorization")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Authorization { get; set; }

    [JsonProperty("customer")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Customer { get; set; }

    [JsonProperty("merchant_id")]
    public long? MerchantId { get; set; }

    [JsonProperty("merchant_name")]
    public string? MerchantName { get; set; }

    [JsonProperty("expire_action")]
    public string? ExpireAction { get; set; }

    [JsonProperty("split_code")]
    public string? SplitCode { get; set; }

    [JsonProperty("split")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Split { get; set; }
}
