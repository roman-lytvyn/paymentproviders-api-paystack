using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class RefundCreateResponseDataTransactionAuthorization
{
    [JsonProperty("exp_month")]
    public object? ExpMonth { get; set; }

    [JsonProperty("exp_year")]
    public object? ExpYear { get; set; }

    [JsonProperty("account_name")]
    public object? AccountName { get; set; }
}
