using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferRecipientBulkCreateResponseData
{
    [JsonProperty("success")]
    public List<object>? Success { get; set; }

    [JsonProperty("errors")]
    public List<TransferRecipientErrorsArray>? Errors { get; set; }
}
