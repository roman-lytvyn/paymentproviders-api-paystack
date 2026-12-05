using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferRecipientUpdate
{
    /// <summary>Recipient's name</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Recipient's email address</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }
}
