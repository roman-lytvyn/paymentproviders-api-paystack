using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>Storefronts.ListAsync</c>.</summary>
public class StorefrontsListOptions
{
    /// <summary>Number of records to fetch per request</summary>
    public long? PerPage { get; set; }

    /// <summary>The offset to retrieve data from</summary>
    public long? Page { get; set; }

    /// <seealso cref="StorefrontsListStatus"/>
    public string? Status { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("perPage", PerPage)
            .Add("page", Page)
            .Add("status", Status)
            .Values;
}
