using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>PaymentRequests.ListAsync</c>.</summary>
public class PaymentRequestsListOptions
{
    /// <summary>Number of records to fetch per page</summary>
    public long? PerPage { get; set; }

    /// <summary>The section to retrieve</summary>
    public long? Page { get; set; }

    /// <summary>Customer ID</summary>
    public string? Customer { get; set; }

    /// <summary>Invoice status to filter</summary>
    /// <seealso cref="PaymentRequestsListStatus"/>
    public string? Status { get; set; }

    /// <summary>If your integration supports more than one currency, choose the one to filter</summary>
    public string? Currency { get; set; }

    /// <summary>The start date</summary>
    public string? From { get; set; }

    /// <summary>The end date</summary>
    public string? To { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("perPage", PerPage)
            .Add("page", Page)
            .Add("customer", Customer)
            .Add("status", Status)
            .Add("currency", Currency)
            .Add("from", From)
            .Add("to", To)
            .Values;
}
