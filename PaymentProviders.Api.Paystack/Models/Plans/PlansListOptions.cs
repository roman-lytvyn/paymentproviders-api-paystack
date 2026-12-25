using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>Plans.ListAsync</c>.</summary>
public class PlansListOptions
{
    /// <summary>Number of records to fetch per page</summary>
    public long? PerPage { get; set; }

    /// <summary>The section to retrieve</summary>
    public long? Page { get; set; }

    /// <summary>Specify interval of the plan</summary>
    /// <seealso cref="PlansListInterval"/>
    public string? Interval { get; set; }

    /// <summary>The amount on the plans to retrieve</summary>
    public long? Amount { get; set; }

    /// <summary>The start date</summary>
    public string? From { get; set; }

    /// <summary>The end date</summary>
    public string? To { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("perPage", PerPage)
            .Add("page", Page)
            .Add("interval", Interval)
            .Add("amount", Amount)
            .Add("from", From)
            .Add("to", To)
            .Values;
}
