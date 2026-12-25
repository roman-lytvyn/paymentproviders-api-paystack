using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>Disputes.ListAsync</c>.</summary>
public class DisputesListOptions
{
    /// <summary>Number of records to fetch per page</summary>
    public long? PerPage { get; set; }

    /// <summary>The section to retrieve</summary>
    public long? Page { get; set; }

    /// <summary>Dispute status</summary>
    /// <seealso cref="DisputesListStatus"/>
    public string? Status { get; set; }

    /// <summary>Transaction ID</summary>
    public string? Transaction { get; set; }

    /// <summary>The start date</summary>
    public string? From { get; set; }

    /// <summary>The end date</summary>
    public string? To { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("perPage", PerPage)
            .Add("page", Page)
            .Add("status", Status)
            .Add("transaction", Transaction)
            .Add("from", From)
            .Add("to", To)
            .Values;
}
