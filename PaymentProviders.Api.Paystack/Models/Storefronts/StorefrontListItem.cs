using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class StorefrontListItem
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("slug")]
    public string? Slug { get; set; }

    [JsonProperty("orders_count")]
    public long? OrdersCount { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("revenue")]
    public dynamic? Revenue { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("products")]
    public List<dynamic>? Products { get; set; }

    [JsonProperty("contacts")]
    public List<dynamic>? Contacts { get; set; }

    [JsonProperty("social_media")]
    public List<dynamic>? SocialMedia { get; set; }

    [JsonProperty("shipping_fees")]
    public List<dynamic>? ShippingFees { get; set; }
}
