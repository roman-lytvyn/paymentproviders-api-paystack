using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PaymentRequestNotificationsArray
{
    [JsonProperty("sent_at")]
    public string? SentAt { get; set; }

    [JsonProperty("channel")]
    public string? Channel { get; set; }
}
