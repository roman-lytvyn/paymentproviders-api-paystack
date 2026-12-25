using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>A list of charge object</summary>
public class BulkChargeInitiate
{
    /// <summary>Customer's card authorization code</summary>
    [JsonProperty("authorization")]
    public string? Authorization { get; set; }

    /// <summary>Amount to charge on the authorization</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>A unique identifier containing lowercase letters <c>(a-z)</c>, digits <c>(0-9)</c> and these symbols: dash (<c>-</c>), underscore(<c>_</c>)</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>A flag to indicate if you want us to try recouping lower amounts when the customer has insufficient fund</summary>
    [JsonProperty("attempt_partial_debit")]
    public bool? AttemptPartialDebit { get; set; }

    /// <summary>Minimum amount to charge if the attempt_partial_debit flag is set</summary>
    [JsonProperty("at_least")]
    public long? AtLeast { get; set; }

    /// <summary>JSON object of custom data</summary>
    [JsonProperty("metadata")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Metadata { get; set; }
}
