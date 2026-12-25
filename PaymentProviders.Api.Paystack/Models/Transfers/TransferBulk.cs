using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferBulk
{
    /// <summary>The source of funds for the transfer.</summary>
    [JsonProperty("source")]
    public string? Source { get; set; }

    /// <summary>Specify the currency of the transfer.</summary>
    /// <seealso cref="TransferBulkCurrency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>A list of transfer object</summary>
    [JsonProperty("transfers")]
    public List<TransferBase>? Transfers { get; set; }
}
