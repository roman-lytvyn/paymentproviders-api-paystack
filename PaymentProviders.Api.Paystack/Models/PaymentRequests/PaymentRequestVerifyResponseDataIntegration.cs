using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PaymentRequestVerifyResponseDataIntegration
{
    [JsonProperty("key")]
    public string? Key { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("logo")]
    public string? Logo { get; set; }

    [JsonProperty("allowed_currencies")]
    public List<string>? AllowedCurrencies { get; set; }
}
