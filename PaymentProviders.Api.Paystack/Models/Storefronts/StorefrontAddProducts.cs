using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class StorefrontAddProducts
{
    /// <summary>An array of product IDs</summary>
    [JsonProperty("products")]
    public List<long>? Products { get; set; }
}
