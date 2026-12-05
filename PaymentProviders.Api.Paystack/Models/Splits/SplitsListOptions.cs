using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>Splits.ListAsync</c>.</summary>
public class SplitsListOptions
{
    /// <summary>Filter by subaccount code</summary>
    public string? SubaccountCode { get; set; }

    /// <summary>The name of the split</summary>
    public string? Name { get; set; }

    /// <summary>The status of the split</summary>
    public bool? Active { get; set; }

    /// <summary>The number of records to fetch per request</summary>
    public long? PerPage { get; set; }

    /// <summary>The offset to retrieve data from</summary>
    public long? Page { get; set; }

    /// <summary>The start date</summary>
    public string? From { get; set; }

    /// <summary>The end date</summary>
    public string? To { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("subaccount_code", SubaccountCode)
            .Add("name", Name)
            .Add("active", Active)
            .Add("perPage", PerPage)
            .Add("page", Page)
            .Add("from", From)
            .Add("to", To)
            .Values;
}
