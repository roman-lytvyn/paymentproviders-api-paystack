using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DirectDebitActivationChargeRequest
{
    /// <summary>Array of customer IDs to trigger activation charge for</summary>
    [JsonProperty("customer_ids")]
    public List<long>? CustomerIds { get; set; }
}
