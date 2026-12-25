using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PageUpdate
{
    /// <summary>Name of page</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The description of the page</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Amount should be in the subunit of the currency</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Set to false to deactivate page url</summary>
    [JsonProperty("active")]
    public bool? Active { get; set; }
}
