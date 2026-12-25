using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class TransactionVerifyResponseDataAuthorization
{
    [JsonProperty("authorization_code")]
    public string? AuthorizationCode { get; set; }

    [JsonProperty("bin")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Bin { get; set; }

    [JsonProperty("last4")]
    public string? Last4 { get; set; }

    [JsonProperty("exp_month")]
    public string? ExpMonth { get; set; }

    [JsonProperty("exp_year")]
    public string? ExpYear { get; set; }

    [JsonProperty("channel")]
    public string? Channel { get; set; }

    [JsonProperty("card_type")]
    public string? CardType { get; set; }

    [JsonProperty("bank")]
    public string? Bank { get; set; }

    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    [JsonProperty("brand")]
    public string? Brand { get; set; }

    [JsonProperty("reusable")]
    public bool? Reusable { get; set; }

    [JsonProperty("signature")]
    public string? Signature { get; set; }

    [JsonProperty("account_name")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? AccountName { get; set; }

    [JsonProperty("receiver_bank_account_number")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? ReceiverBankAccountNumber { get; set; }

    [JsonProperty("receiver_bank")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? ReceiverBank { get; set; }
}
