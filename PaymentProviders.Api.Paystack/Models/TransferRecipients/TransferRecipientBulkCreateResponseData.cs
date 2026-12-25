using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferRecipientBulkCreateResponseData
{
    [JsonProperty("success", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Success { get; set; }

    [JsonProperty("errors")]
    public List<TransferRecipientErrorsArray>? Errors { get; set; }
}
