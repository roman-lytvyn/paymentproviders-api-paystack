using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class SubscriptionCreate
{
    /// <summary>Customer's email address or customer code</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }

    /// <summary>Plan code</summary>
    [JsonProperty("plan")]
    public string? Plan { get; set; }

    /// <summary>If customer has multiple authorizations, you can set the desired authorization you wish to use for this subscription here. If this is not supplied, the customer's most recent authorization would be used</summary>
    [JsonProperty("authorization")]
    public string? Authorization { get; set; }

    /// <summary>Set the date for the first debit. (ISO 8601 format) e.g. 2017-05-16T00:30:13+01:00</summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }
}
