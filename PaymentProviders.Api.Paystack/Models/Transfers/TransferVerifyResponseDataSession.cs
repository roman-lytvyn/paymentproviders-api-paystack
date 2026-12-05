using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferVerifyResponseDataSession
{
    [JsonProperty("provider")]
    public object? Provider { get; set; }

    [JsonProperty("id")]
    public object? Id { get; set; }
}
