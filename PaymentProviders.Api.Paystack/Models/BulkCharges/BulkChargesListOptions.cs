using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>BulkCharges.ListAsync</c>.</summary>
public class BulkChargesListOptions
{
    /// <summary>Number of records to fetch per page</summary>
    public long? PerPage { get; set; }

    /// <summary>The offset to retrieve data from</summary>
    public long? Page { get; set; }

    /// <summary>Filter by the status of the charges</summary>
    /// <seealso cref="BulkChargesListStatus"/>
    public string? Status { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("perPage", PerPage)
            .Add("page", Page)
            .Add("status", Status)
            .Values;
}
