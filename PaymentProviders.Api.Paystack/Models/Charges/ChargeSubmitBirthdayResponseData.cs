using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ChargeSubmitBirthdayResponseData
{
    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("display_text")]
    public string? DisplayText { get; set; }
}
