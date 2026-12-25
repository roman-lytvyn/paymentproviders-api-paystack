using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class RefundCreateResponseData
{
    [JsonProperty("transaction")]
    public RefundCreateResponseDataTransaction? Transaction { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("deducted_amount")]
    public long? DeductedAmount { get; set; }

    [JsonProperty("channel")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Channel { get; set; }

    [JsonProperty("merchant_note")]
    public string? MerchantNote { get; set; }

    [JsonProperty("customer_note")]
    public string? CustomerNote { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("refunded_by")]
    public string? RefundedBy { get; set; }

    [JsonProperty("expected_at")]
    public string? ExpectedAt { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("fully_deducted")]
    public bool? FullyDeducted { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }
}
