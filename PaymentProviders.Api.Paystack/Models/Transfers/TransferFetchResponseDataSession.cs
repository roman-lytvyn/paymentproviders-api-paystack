using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferFetchResponseDataSession
{
    [JsonProperty("provider")]
    public dynamic? Provider { get; set; }

    [JsonProperty("id")]
    public dynamic? Id { get; set; }
}
