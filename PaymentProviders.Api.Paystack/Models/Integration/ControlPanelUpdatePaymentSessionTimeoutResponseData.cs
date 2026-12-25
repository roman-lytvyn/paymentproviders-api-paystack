using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ControlPanelUpdatePaymentSessionTimeoutResponseData
{
    [JsonProperty("payment_session_timeout")]
    public long? PaymentSessionTimeout { get; set; }
}
