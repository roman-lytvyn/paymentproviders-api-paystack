using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerCreate
{
    /// <summary>Customer's email address</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Customer's first name</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Customer's last name</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Customer's phone number</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>Stringified JSON object of custom data</summary>
    [JsonProperty("metadata")]
    public string? Metadata { get; set; }
}
