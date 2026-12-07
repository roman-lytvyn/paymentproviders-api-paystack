using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class OrderCreateResponseData
{
    [JsonProperty("discounts")]
    public List<dynamic>? Discounts { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("shipping_address")]
    public dynamic? ShippingAddress { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("customer")]
    public long? Customer { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("pay_for_me")]
    public bool? PayForMe { get; set; }

    [JsonProperty("shipping")]
    public OrderCreateResponseDataShipping? Shipping { get; set; }

    [JsonProperty("shipping_fees")]
    public long? ShippingFees { get; set; }

    [JsonProperty("shipping_method")]
    public OrderCreateResponseDataShippingMethod? ShippingMethod { get; set; }

    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    [JsonProperty("order_code")]
    public string? OrderCode { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("refunded")]
    public bool? Refunded { get; set; }

    [JsonProperty("is_viewed")]
    public bool? IsViewed { get; set; }

    [JsonProperty("expiration_date")]
    public dynamic? ExpirationDate { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("items")]
    public List<dynamic>? Items { get; set; }

    [JsonProperty("pay_for_me_code")]
    public string? PayForMeCode { get; set; }

    [JsonProperty("discount_amount")]
    public long? DiscountAmount { get; set; }
}
