using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class OrderItemsArray
{
    [JsonProperty("order_item_id")]
    public long? OrderItemId { get; set; }

    [JsonProperty("orderId")]
    public long? OrderId { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("item")]
    public long? Item { get; set; }

    [JsonProperty("current_total_items_price")]
    public long? CurrentTotalItemsPrice { get; set; }

    [JsonProperty("files")]
    public string? Files { get; set; }

    [JsonProperty("order")]
    public long? Order { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("product_level_type")]
    public string? ProductLevelType { get; set; }

    [JsonProperty("product_id")]
    public long? ProductId { get; set; }

    [JsonProperty("product_success_message")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? ProductSuccessMessage { get; set; }

    [JsonProperty("product_redirect_url")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? ProductRedirectUrl { get; set; }

    [JsonProperty("IFNULL(p1.expires_in, p2.expires_in)")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? IFNULLP1ExpiresInP2ExpiresIn { get; set; }

    [JsonProperty("product_quantity_sold")]
    public long? ProductQuantitySold { get; set; }

    [JsonProperty("product_notification_emails")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? ProductNotificationEmails { get; set; }

    [JsonProperty("IFNULL(p1.metadata, p2.metadata)")]
    public string? IFNULLP1MetadataP2Metadata { get; set; }

    [JsonProperty("storefront_redirect_url")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? StorefrontRedirectUrl { get; set; }

    [JsonProperty("storefront_success_message")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? StorefrontSuccessMessage { get; set; }
}
