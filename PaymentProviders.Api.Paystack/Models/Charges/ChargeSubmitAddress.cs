using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ChargeSubmitAddress
{
    /// <summary>Customer's address</summary>
    [JsonProperty("address")]
    public string? Address { get; set; }

    /// <summary>Customer's city</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>Customer's state</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Customer's zipcode</summary>
    [JsonProperty("zip_code")]
    public string? ZipCode { get; set; }

    /// <summary>The reference of the ongoing transaction</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
