using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class CustomerInitializeDirectDebitRequest
{
    [JsonProperty("account")]
    public CustomerInitializeDirectDebitAccount? Account { get; set; }

    [JsonProperty("address")]
    public CustomerInitializeDirectDebitAddress? Address { get; set; }
}
