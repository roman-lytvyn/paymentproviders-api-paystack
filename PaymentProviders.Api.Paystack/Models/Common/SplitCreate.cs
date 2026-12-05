using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Split configuration for transactions</summary>
public class SplitCreate
{
    /// <summary>Name of the transaction split</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The type of transaction split you want to create.</summary>
    /// <seealso cref="SplitCreateType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>A list of object containing subaccount code and number of shares</summary>
    [JsonProperty("subaccounts")]
    public List<SplitSubaccounts>? Subaccounts { get; set; }

    /// <summary>The transaction currency</summary>
    /// <seealso cref="SplitCreateCurrency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>This allows you specify how the transaction charge should be processed</summary>
    /// <seealso cref="SplitCreateBearerType"/>
    [JsonProperty("bearer_type")]
    public string? BearerType { get; set; }

    /// <summary>This is the subaccount code of the customer or partner that would bear the transaction charge if you specified subaccount as the bearer type</summary>
    [JsonProperty("bearer_subaccount")]
    public string? BearerSubaccount { get; set; }
}
