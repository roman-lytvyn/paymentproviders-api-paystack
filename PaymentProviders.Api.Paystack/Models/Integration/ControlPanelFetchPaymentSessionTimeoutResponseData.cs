using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ControlPanelFetchPaymentSessionTimeoutResponseData
{
    [JsonProperty("payment_session_timeout")]
    public long? PaymentSessionTimeout { get; set; }
}
