using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PreauthorizationReserveRequest
{
    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("authorization_code")]
    public string? AuthorizationCode { get; set; }
}
