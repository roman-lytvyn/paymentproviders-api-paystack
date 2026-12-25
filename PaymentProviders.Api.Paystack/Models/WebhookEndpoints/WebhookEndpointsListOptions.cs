using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>WebhookEndpoints.ListAsync</c>.</summary>
public class WebhookEndpointsListOptions
{
    public long? Limit { get; set; }

    public string? Next { get; set; }

    public string? Previous { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("limit", Limit)
            .Add("next", Next)
            .Add("previous", Previous)
            .Values;
}
