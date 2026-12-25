using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class StorefrontCreate
{
    /// <summary>Name of the storefront</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>A unique identifier to access your store. Once the storefront is created, it can be accessed from https://paystack.shop/your-slug</summary>
    [JsonProperty("slug")]
    public string? Slug { get; set; }

    /// <summary>Currency for prices of products in your storefront.</summary>
    /// <seealso cref="StorefrontCreateCurrency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The description of the storefront</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }
}
