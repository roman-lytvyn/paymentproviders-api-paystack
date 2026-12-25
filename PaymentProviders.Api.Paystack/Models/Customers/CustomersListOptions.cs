using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>Customers.ListAsync</c>.</summary>
public class CustomersListOptions
{
    /// <summary>A flag to indicate if cursor based pagination should be used</summary>
    public bool? UseCursor { get; set; }

    /// <summary>An alphanumeric value returned for every cursor based retrieval, used to retrieve the next set of data</summary>
    public string? Next { get; set; }

    /// <summary>An alphanumeric value returned for every cursor based retrieval, used to retrieve the previous set of data</summary>
    public string? Previous { get; set; }

    /// <summary>The start date</summary>
    public string? From { get; set; }

    /// <summary>The end date</summary>
    public string? To { get; set; }

    /// <summary>The number of records to fetch per request</summary>
    public string? PerPage { get; set; }

    /// <summary>The offset to retrieve data from</summary>
    public string? Page { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("use_cursor", UseCursor)
            .Add("next", Next)
            .Add("previous", Previous)
            .Add("from", From)
            .Add("to", To)
            .Add("perPage", PerPage)
            .Add("page", Page)
            .Values;
}
