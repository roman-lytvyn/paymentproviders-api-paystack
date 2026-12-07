using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class RefundCreateResponseDataTransactionAuthorization
{
    [JsonProperty("exp_month")]
    public dynamic? ExpMonth { get; set; }

    [JsonProperty("exp_year")]
    public dynamic? ExpYear { get; set; }

    [JsonProperty("account_name")]
    public dynamic? AccountName { get; set; }
}
