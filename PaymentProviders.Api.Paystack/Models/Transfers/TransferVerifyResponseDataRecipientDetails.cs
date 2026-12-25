using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class TransferVerifyResponseDataRecipientDetails
{
    [JsonProperty("authorization_code")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? AuthorizationCode { get; set; }

    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    [JsonProperty("bank_code")]
    public string? BankCode { get; set; }

    [JsonProperty("bank_name")]
    public string? BankName { get; set; }
}
