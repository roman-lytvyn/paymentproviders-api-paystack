using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class StorefrontCreateResponseData
{
    [JsonProperty("social_media", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? SocialMedia { get; set; }

    [JsonProperty("contacts")]
    public List<StorefrontContactsArray>? Contacts { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("slug")]
    public string? Slug { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("welcome_message")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? WelcomeMessage { get; set; }

    [JsonProperty("success_message")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? SuccessMessage { get; set; }

    [JsonProperty("redirect_url")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? RedirectUrl { get; set; }

    [JsonProperty("description")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Description { get; set; }

    [JsonProperty("delivery_note")]
    public string? DeliveryNote { get; set; }

    [JsonProperty("background_color")]
    public string? BackgroundColor { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("shippable")]
    public bool? Shippable { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("digital_product_expiry")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? DigitalProductExpiry { get; set; }

    [JsonProperty("metadata")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Metadata { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("products", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Products { get; set; }

    [JsonProperty("shipping_fees", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? ShippingFees { get; set; }
}
