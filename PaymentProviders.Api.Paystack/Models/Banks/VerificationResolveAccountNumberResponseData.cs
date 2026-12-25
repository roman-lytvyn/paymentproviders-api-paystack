using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class VerificationResolveAccountNumberResponseData
{
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    [JsonProperty("bank_id")]
    public long? BankId { get; set; }
}
