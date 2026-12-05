using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeExportResponseData
{
    [JsonProperty("path")]
    public string? Path { get; set; }

    [JsonProperty("expiresAt")]
    public string? ExpiresAt { get; set; }
}
