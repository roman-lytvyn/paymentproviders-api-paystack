using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class PageProductsArray
{
    [JsonProperty("product_id")]
    public long? ProductId { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("product_code")]
    public string? ProductCode { get; set; }

    [JsonProperty("page")]
    public long? Page { get; set; }

    [JsonProperty("price")]
    public long? Price { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("features")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Features { get; set; }

    [JsonProperty("is_shippable")]
    public long? IsShippable { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("active")]
    public long? Active { get; set; }

    [JsonProperty("in_stock")]
    public long? InStock { get; set; }
}
