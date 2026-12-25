using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>Miscellaneous.ListStatesAsync</c>.</summary>
public class MiscellaneousListStatesOptions
{
    /// <summary>The country code of the states to list. It is gotten after the charge request</summary>
    public string? Country { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("country", Country)
            .Values;
}
