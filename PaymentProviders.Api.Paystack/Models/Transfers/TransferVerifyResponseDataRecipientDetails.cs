using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferVerifyResponseDataRecipientDetails
{
    [JsonProperty("authorization_code")]
    public dynamic? AuthorizationCode { get; set; }

    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    [JsonProperty("bank_code")]
    public string? BankCode { get; set; }

    [JsonProperty("bank_name")]
    public string? BankName { get; set; }
}
