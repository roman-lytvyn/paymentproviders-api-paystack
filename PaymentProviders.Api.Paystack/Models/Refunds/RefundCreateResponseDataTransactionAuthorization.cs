using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class RefundCreateResponseDataTransactionAuthorization
{
    [JsonProperty("exp_month")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? ExpMonth { get; set; }

    [JsonProperty("exp_year")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? ExpYear { get; set; }

    [JsonProperty("account_name")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? AccountName { get; set; }
}
