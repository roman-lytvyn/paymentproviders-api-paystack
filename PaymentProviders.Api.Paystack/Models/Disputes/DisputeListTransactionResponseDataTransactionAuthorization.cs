using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeListTransactionResponseDataTransactionAuthorization
{
    [JsonProperty("receiver_bank_account_number")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? ReceiverBankAccountNumber { get; set; }

    [JsonProperty("receiver_bank")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? ReceiverBank { get; set; }
}
