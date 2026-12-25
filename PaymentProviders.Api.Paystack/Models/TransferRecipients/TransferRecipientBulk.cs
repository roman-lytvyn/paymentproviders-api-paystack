using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferRecipientBulk
{
    /// <summary>A list of transfer recipient object.</summary>
    [JsonProperty("batch")]
    public List<TransferRecipientCreate>? Batch { get; set; }
}
