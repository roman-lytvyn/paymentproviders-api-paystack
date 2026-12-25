using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>The collection of items that make up the order</summary>
public class OrderItems
{
    /// <summary>The product ID of the item</summary>
    [JsonProperty("item")]
    public long? Item { get; set; }

    /// <summary>The type of the item. <c>product</c> is currently the acceptable value</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The number of items to get</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>The cost of the item</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }
}
