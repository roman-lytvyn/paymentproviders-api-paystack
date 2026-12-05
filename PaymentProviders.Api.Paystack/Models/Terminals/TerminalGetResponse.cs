using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TerminalGetResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public TerminalGetResponseData? Data { get; set; }
}
