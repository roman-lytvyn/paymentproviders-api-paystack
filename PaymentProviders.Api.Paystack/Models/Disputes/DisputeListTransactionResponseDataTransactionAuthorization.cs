using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeListTransactionResponseDataTransactionAuthorization
{
    [JsonProperty("receiver_bank_account_number")]
    public dynamic? ReceiverBankAccountNumber { get; set; }

    [JsonProperty("receiver_bank")]
    public dynamic? ReceiverBank { get; set; }
}
