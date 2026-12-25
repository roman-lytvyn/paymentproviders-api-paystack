using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>Subscriptions.ListAsync</c>.</summary>
public class SubscriptionsListOptions
{
    /// <summary>Number of records to fetch per page</summary>
    public long? PerPage { get; set; }

    /// <summary>The section to retrieve</summary>
    public long? Page { get; set; }

    /// <summary>Plan ID</summary>
    public long? Plan { get; set; }

    /// <summary>Customer ID</summary>
    public string? Customer { get; set; }

    /// <summary>The start date</summary>
    public string? From { get; set; }

    /// <summary>The end date</summary>
    public string? To { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("perPage", PerPage)
            .Add("page", Page)
            .Add("plan", Plan)
            .Add("customer", Customer)
            .Add("from", From)
            .Add("to", To)
            .Values;
}
