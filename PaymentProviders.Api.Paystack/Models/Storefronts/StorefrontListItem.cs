using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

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
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Revenue { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("products", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Products { get; set; }

    [JsonProperty("contacts", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Contacts { get; set; }

    [JsonProperty("social_media", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? SocialMedia { get; set; }

    [JsonProperty("shipping_fees", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? ShippingFees { get; set; }
}
