using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferVerifyResponseDataSession
{
    [JsonProperty("provider")]
    public dynamic? Provider { get; set; }

    [JsonProperty("id")]
    public dynamic? Id { get; set; }
}
