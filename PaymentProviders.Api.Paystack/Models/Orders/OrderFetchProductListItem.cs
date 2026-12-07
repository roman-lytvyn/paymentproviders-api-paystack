using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class OrderFetchProductListItem
{
    [JsonProperty("order_id")]
    public long? OrderId { get; set; }

    [JsonProperty("transaction")]
    public long? Transaction { get; set; }

    [JsonProperty("order_code")]
    public string? OrderCode { get; set; }

    [JsonProperty("customer")]
    public long? Customer { get; set; }

    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    [JsonProperty("customer_name")]
    public string? CustomerName { get; set; }

    [JsonProperty("phone")]
    public string? Phone { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("product_code")]
    public string? ProductCode { get; set; }

    [JsonProperty("product_id")]
    public long? ProductId { get; set; }

    [JsonProperty("product_name")]
    public string? ProductName { get; set; }

    [JsonProperty("price")]
    public long? Price { get; set; }

    [JsonProperty("quantity_sold")]
    public long? QuantitySold { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("variant_id")]
    public dynamic? VariantId { get; set; }

    [JsonProperty("variant_price")]
    public dynamic? VariantPrice { get; set; }

    [JsonProperty("variant_code")]
    public dynamic? VariantCode { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("shipping_method")]
    public dynamic? ShippingMethod { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("shipping_address")]
    public dynamic? ShippingAddress { get; set; }

    [JsonProperty("refunded")]
    public bool? Refunded { get; set; }

    [JsonProperty("shipping")]
    public dynamic? Shipping { get; set; }

    [JsonProperty("paid_at")]
    public string? PaidAt { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    [JsonProperty("is_shipped")]
    public bool? IsShipped { get; set; }

    [JsonProperty("is_viewed")]
    public long? IsViewed { get; set; }

    [JsonProperty("delivery_note")]
    public dynamic? DeliveryNote { get; set; }

    [JsonProperty("shipping_fee")]
    public dynamic? ShippingFee { get; set; }

    [JsonProperty("amount_paid")]
    public long? AmountPaid { get; set; }

    [JsonProperty("storefront_slug")]
    public string? StorefrontSlug { get; set; }
}
