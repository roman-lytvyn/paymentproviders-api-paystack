using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferVerifyResponseDataSession
{
    [JsonProperty("provider")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Provider { get; set; }

    [JsonProperty("id")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Id { get; set; }
}
