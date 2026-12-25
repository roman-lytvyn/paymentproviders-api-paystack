using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferBulkListItem
{
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("recipient")]
    public string? Recipient { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("transfer_code")]
    public string? TransferCode { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }
}
