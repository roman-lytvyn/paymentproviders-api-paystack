using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransactionExportResponseData
{
    [JsonProperty("path")]
    public string? Path { get; set; }

    [JsonProperty("expiresAt")]
    public string? ExpiresAt { get; set; }
}
