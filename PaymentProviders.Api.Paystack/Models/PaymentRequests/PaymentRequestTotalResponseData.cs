using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PaymentRequestTotalResponseData
{
    [JsonProperty("pending")]
    public List<PaymentRequestPendingArray>? Pending { get; set; }

    [JsonProperty("successful")]
    public List<PaymentRequestSuccessfulArray>? Successful { get; set; }

    [JsonProperty("total")]
    public List<PaymentRequestTotalArray>? Total { get; set; }
}
