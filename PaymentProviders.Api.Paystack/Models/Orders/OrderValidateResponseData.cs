using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class OrderValidateResponseData
{
    [JsonProperty("order_code")]
    public string? OrderCode { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("refunded")]
    public bool? Refunded { get; set; }

    [JsonProperty("paid_at")]
    public dynamic? PaidAt { get; set; }

    [JsonProperty("shipping_address")]
    public dynamic? ShippingAddress { get; set; }

    [JsonProperty("metadata")]
    public dynamic? Metadata { get; set; }

    [JsonProperty("shipping_fees")]
    public long? ShippingFees { get; set; }

    [JsonProperty("shipping_method")]
    public dynamic? ShippingMethod { get; set; }

    [JsonProperty("is_viewed")]
    public bool? IsViewed { get; set; }

    [JsonProperty("expiration_date")]
    public string? ExpirationDate { get; set; }

    [JsonProperty("pay_for_me")]
    public bool? PayForMe { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("integration")]
    public OrderValidateResponseDataIntegration? Integration { get; set; }

    [JsonProperty("transaction")]
    public dynamic? Transaction { get; set; }

    [JsonProperty("page")]
    public dynamic? Page { get; set; }

    [JsonProperty("customer")]
    public OrderValidateResponseDataCustomer? Customer { get; set; }

    [JsonProperty("shipping")]
    public dynamic? Shipping { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("payer")]
    public dynamic? Payer { get; set; }
}
