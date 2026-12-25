using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class OrderCreateResponseData
{
    [JsonProperty("discounts", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Discounts { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("shipping_address")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? ShippingAddress { get; set; }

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
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Metadata { get; set; }

    [JsonProperty("order_code")]
    public string? OrderCode { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("refunded")]
    public bool? Refunded { get; set; }

    [JsonProperty("is_viewed")]
    public bool? IsViewed { get; set; }

    [JsonProperty("expiration_date")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? ExpirationDate { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("items", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Items { get; set; }

    [JsonProperty("pay_for_me_code")]
    public string? PayForMeCode { get; set; }

    [JsonProperty("discount_amount")]
    public long? DiscountAmount { get; set; }
}
