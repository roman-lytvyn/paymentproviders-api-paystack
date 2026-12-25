using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class WebhookEventResendRequest
{
    [JsonProperty("ids")]
    public List<string>? Ids { get; set; }
}
