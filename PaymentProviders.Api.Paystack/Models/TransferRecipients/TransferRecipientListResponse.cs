using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferRecipientListResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<TransferRecipientListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public TransferRecipientListResponseMeta? Meta { get; set; }
}
