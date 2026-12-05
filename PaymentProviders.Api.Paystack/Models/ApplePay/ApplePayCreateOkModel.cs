using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ApplePayCreateOkModel
{
    /// <summary>An indicator</summary>
    [JsonProperty("status")]
    public bool? Status { get; set; }

    /// <summary>A short description of the response</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }
}
