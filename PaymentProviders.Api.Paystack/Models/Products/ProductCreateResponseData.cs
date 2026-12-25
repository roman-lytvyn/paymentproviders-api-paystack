using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class ProductCreateResponseData
{
    [JsonProperty("variants_options", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? VariantsOptions { get; set; }

    [JsonProperty("variants", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Variants { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("price")]
    public long? Price { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("is_shippable")]
    public bool? IsShippable { get; set; }

    [JsonProperty("unlimited")]
    public bool? Unlimited { get; set; }

    [JsonProperty("files", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Files { get; set; }

    [JsonProperty("shipping_fields")]
    public ProductCreateResponseDataShippingFields? ShippingFields { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("metadata")]
    public ProductCreateResponseDataMetadata? Metadata { get; set; }

    [JsonProperty("slug")]
    public string? Slug { get; set; }

    [JsonProperty("product_code")]
    public string? ProductCode { get; set; }

    [JsonProperty("quantity_sold")]
    public long? QuantitySold { get; set; }

    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("deleted_at")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? DeletedAt { get; set; }

    [JsonProperty("in_stock")]
    public bool? InStock { get; set; }

    [JsonProperty("minimum_orderable")]
    public long? MinimumOrderable { get; set; }

    [JsonProperty("maximum_orderable")]
    public long? MaximumOrderable { get; set; }

    [JsonProperty("redirect_url")]
    public string? RedirectUrl { get; set; }

    [JsonProperty("low_stock_alert")]
    public bool? LowStockAlert { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }
}
