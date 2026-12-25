using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class ProductUpdate
{
    /// <summary>Name of product</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The description of the product</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Price should be in kobo if currency is NGN, pesewas, if currency is GHS, and cents, if currency is ZAR</summary>
    [JsonProperty("price")]
    public long? Price { get; set; }

    /// <summary>Currency in which price is set. Allowed values are: NGN, GHS, ZAR or USD</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Set to true if the product has unlimited stock. Leave as false if the product has limited stock</summary>
    [JsonProperty("unlimited")]
    public bool? Unlimited { get; set; }

    /// <summary>Number of products in stock. Use if limited is true</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>The split code if sharing the transaction with partners</summary>
    [JsonProperty("split_code")]
    public string? SplitCode { get; set; }

    /// <summary>JSON object of custom data</summary>
    [JsonProperty("metadata")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Metadata { get; set; }
}
