using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PageProduct
{
    /// <summary>A list of IDs of products to add to a page.</summary>
    [JsonProperty("products")]
    public List<long>? Products { get; set; }
}
