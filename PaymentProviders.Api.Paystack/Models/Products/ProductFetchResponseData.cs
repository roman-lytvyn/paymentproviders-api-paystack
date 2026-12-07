using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ProductFetchResponseData
{
    [JsonProperty("digital_assets")]
    public List<dynamic>? DigitalAssets { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("product_code")]
    public string? ProductCode { get; set; }

    [JsonProperty("price")]
    public long? Price { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("quantity_sold")]
    public dynamic? QuantitySold { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("files")]
    public List<dynamic>? Files { get; set; }

    [JsonProperty("file_path")]
    public dynamic? FilePath { get; set; }

    [JsonProperty("is_shippable")]
    public bool? IsShippable { get; set; }

    [JsonProperty("shipping_fields")]
    public ProductFetchResponseDataShippingFields? ShippingFields { get; set; }

    [JsonProperty("unlimited")]
    public bool? Unlimited { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("features")]
    public dynamic? Features { get; set; }

    [JsonProperty("in_stock")]
    public bool? InStock { get; set; }

    [JsonProperty("metadata")]
    public ProductFetchResponseDataMetadata? Metadata { get; set; }

    [JsonProperty("slug")]
    public string? Slug { get; set; }

    [JsonProperty("success_message")]
    public dynamic? SuccessMessage { get; set; }

    [JsonProperty("redirect_url")]
    public dynamic? RedirectUrl { get; set; }

    [JsonProperty("split_code")]
    public dynamic? SplitCode { get; set; }

    [JsonProperty("notification_emails")]
    public dynamic? NotificationEmails { get; set; }

    [JsonProperty("minimum_orderable")]
    public long? MinimumOrderable { get; set; }

    [JsonProperty("maximum_orderable")]
    public dynamic? MaximumOrderable { get; set; }

    [JsonProperty("low_stock_alert")]
    public bool? LowStockAlert { get; set; }

    [JsonProperty("stock_threshold")]
    public dynamic? StockThreshold { get; set; }

    [JsonProperty("expires_in")]
    public dynamic? ExpiresIn { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }
}
