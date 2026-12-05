using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class SplitUpdate
{
    /// <summary>Name of the transaction split</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Toggle status of split. When true, the split is active, else it's inactive</summary>
    [JsonProperty("active")]
    public bool? Active { get; set; }

    /// <summary>This allows you specify how the transaction charge should be processed</summary>
    /// <seealso cref="SplitUpdateBearerType"/>
    [JsonProperty("bearer_type")]
    public string? BearerType { get; set; }

    /// <summary>This is the subaccount code of the customer or partner that would bear the transaction charge if you specified subaccount as the bearer type</summary>
    [JsonProperty("bearer_subaccount")]
    public string? BearerSubaccount { get; set; }
}
