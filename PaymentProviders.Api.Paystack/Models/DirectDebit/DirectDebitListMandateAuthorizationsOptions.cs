using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>DirectDebit.ListMandateAuthorizationsAsync</c>.</summary>
public class DirectDebitListMandateAuthorizationsOptions
{
    /// <summary>The cursor value of the next set of authorizations to fetch. You can get this from the meta object of the response</summary>
    public string? Cursor { get; set; }

    /// <summary>Filter by the authorization status</summary>
    /// <seealso cref="DirectDebitListMandateAuthorizationsStatus"/>
    public string? Status { get; set; }

    /// <summary>The number of authorizations to fetch per request</summary>
    public long? PerPage { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("cursor", Cursor)
            .Add("status", Status)
            .Add("per_page", PerPage)
            .Values;
}
