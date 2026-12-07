using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class StorefrontCreateResponseData
{
    [JsonProperty("social_media")]
    public List<dynamic>? SocialMedia { get; set; }

    [JsonProperty("contacts")]
    public List<StorefrontContactsArray>? Contacts { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("slug")]
    public string? Slug { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("welcome_message")]
    public dynamic? WelcomeMessage { get; set; }

    [JsonProperty("success_message")]
    public dynamic? SuccessMessage { get; set; }

    [JsonProperty("redirect_url")]
    public dynamic? RedirectUrl { get; set; }

    [JsonProperty("description")]
    public dynamic? Description { get; set; }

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
    public dynamic? DigitalProductExpiry { get; set; }

    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("products")]
    public List<dynamic>? Products { get; set; }

    [JsonProperty("shipping_fees")]
    public List<dynamic>? ShippingFees { get; set; }
}
