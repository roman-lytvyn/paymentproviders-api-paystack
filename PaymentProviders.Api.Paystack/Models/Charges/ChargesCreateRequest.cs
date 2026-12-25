using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class ChargesCreateRequest
{
    /// <summary>Customer's email address</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Amount should be in kobo if currency is NGN, pesewas, if currency is GHS, and cents, if currency is ZAR</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>An authorization code to charge.</summary>
    [JsonProperty("authorization_code")]
    public string? AuthorizationCode { get; set; }

    /// <summary>4-digit PIN (send with a non-reusable authorization code)</summary>
    [JsonProperty("pin")]
    public string? Pin { get; set; }

    /// <summary>Unique transaction reference. Only -, .`, = and alphanumeric characters allowed.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>The customer's birthday in the format YYYY-MM-DD e.g 2017-05-16</summary>
    [JsonProperty("birthday")]
    public string? Birthday { get; set; }

    /// <summary>This is the unique identifier of the device a user uses in making payment. Only -, .`, = and alphanumeric characters are allowed.</summary>
    [JsonProperty("device_id")]
    public string? DeviceId { get; set; }

    /// <summary>JSON object of custom data</summary>
    [JsonProperty("metadata")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>The bank object if charging a bank account</summary>
    [JsonProperty("bank")]
    public Bank? Bank { get; set; }

    /// <summary>Details of the mobile service provider</summary>
    [JsonProperty("mobile_money")]
    public MobileMoney? MobileMoney { get; set; }

    /// <summary>The USSD code for the provider to charge</summary>
    [JsonProperty("ussd")]
    public USSD? Ussd { get; set; }

    /// <summary>Details of the EFT provider</summary>
    [JsonProperty("eft")]
    public EFT? Eft { get; set; }
}
