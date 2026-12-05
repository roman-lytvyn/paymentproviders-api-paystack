using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>Terminals.ListAsync</c>.</summary>
public class TerminalsListOptions
{
    /// <summary>A cursor that indicates your place in the list. It can be used to fetch the next page of the list</summary>
    public string? Next { get; set; }

    /// <summary>A cursor that indicates your place in the list. It should be used to fetch the previous page of the list after an intial next request</summary>
    public string? Previous { get; set; }

    /// <summary>Specify how many records you want to retrieve per page</summary>
    public long? PerPage { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("next", Next)
            .Add("previous", Previous)
            .Add("perPage", PerPage)
            .Values;
}
