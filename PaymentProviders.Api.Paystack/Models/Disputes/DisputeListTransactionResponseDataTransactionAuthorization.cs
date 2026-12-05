using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeListTransactionResponseDataTransactionAuthorization
{
    [JsonProperty("receiver_bank_account_number")]
    public object? ReceiverBankAccountNumber { get; set; }

    [JsonProperty("receiver_bank")]
    public object? ReceiverBank { get; set; }
}
