using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class ProductListsListItem
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("product_code")]
    public string? ProductCode { get; set; }

    [JsonProperty("slug")]
    public string? Slug { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("price")]
    public long? Price { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("quantity_sold")]
    public long? QuantitySold { get; set; }

    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("in_stock")]
    public bool? InStock { get; set; }

    [JsonProperty("unlimited")]
    public bool? Unlimited { get; set; }

    [JsonProperty("metadata")]
    public ProductListsListItemMetadata? Metadata { get; set; }

    [JsonProperty("files", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Files { get; set; }

    [JsonProperty("success_message")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? SuccessMessage { get; set; }

    [JsonProperty("redirect_url")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? RedirectUrl { get; set; }

    [JsonProperty("split_code")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? SplitCode { get; set; }

    [JsonProperty("notification_emails")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? NotificationEmails { get; set; }

    [JsonProperty("minimum_orderable")]
    public long? MinimumOrderable { get; set; }

    [JsonProperty("maximum_orderable")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? MaximumOrderable { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("digital_assets", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? DigitalAssets { get; set; }

    [JsonProperty("variant_options", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? VariantOptions { get; set; }

    [JsonProperty("is_shippable")]
    public bool? IsShippable { get; set; }

    [JsonProperty("shipping_fields")]
    public ProductListsListItemShippingFields? ShippingFields { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("low_stock_alert")]
    public long? LowStockAlert { get; set; }
}
