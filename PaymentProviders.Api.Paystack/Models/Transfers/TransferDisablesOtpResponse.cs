using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferDisablesOtpResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }
}
