using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>WebhookEvents.ResendMatchingAsync</c>.</summary>
public class WebhookEventsResendMatchingOptions
{
    public bool? Preview { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("preview", Preview)
            .Values;
}
