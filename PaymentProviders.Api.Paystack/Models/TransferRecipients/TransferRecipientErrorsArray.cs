using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferRecipientErrorsArray
{
    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("records")]
    public List<ErrorRecordsArray>? Records { get; set; }
}
