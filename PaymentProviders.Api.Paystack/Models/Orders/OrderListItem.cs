using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class OrderListItem
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("order_code")]
    public string? OrderCode { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("transaction")]
    public long? Transaction { get; set; }

    [JsonProperty("page")]
    public dynamic? Page { get; set; }

    [JsonProperty("customer")]
    public long? Customer { get; set; }

    [JsonProperty("customer_name")]
    public string? CustomerName { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("shipping_address")]
    public dynamic? ShippingAddress { get; set; }

    [JsonProperty("metadata")]
    public string? Metadata { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("paid_at")]
    public string? PaidAt { get; set; }

    [JsonProperty("shipping")]
    public dynamic? Shipping { get; set; }

    [JsonProperty("shipping_fees")]
    public long? ShippingFees { get; set; }

    [JsonProperty("refunded")]
    public bool? Refunded { get; set; }

    [JsonProperty("is_viewed")]
    public bool? IsViewed { get; set; }

    [JsonProperty("refunded_amount")]
    public dynamic? RefundedAmount { get; set; }

    [JsonProperty("discount_amount")]
    public dynamic? DiscountAmount { get; set; }

    [JsonProperty("discounts")]
    public dynamic? Discounts { get; set; }

    [JsonProperty("items")]
    public List<OrderItemsArray>? Items { get; set; }

    [JsonProperty("fully_refunded")]
    public bool? FullyRefunded { get; set; }
}
