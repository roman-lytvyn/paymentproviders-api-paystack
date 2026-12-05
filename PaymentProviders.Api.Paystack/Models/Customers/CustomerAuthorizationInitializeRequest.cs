using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerAuthorizationInitializeRequest
{
    /// <summary>Customer's email address</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>direct_debit is the only supported option for now</summary>
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    /// <summary>Fully qualified url (e.g. https://example.com/) to redirect your customer to</summary>
    [JsonProperty("callback_url")]
    public string? CallbackUrl { get; set; }

    [JsonProperty("account")]
    public CustomerAuthorizationInitializeAccount? Account { get; set; }

    [JsonProperty("address")]
    public CustomerAuthorizationInitializeAddress? Address { get; set; }
}
