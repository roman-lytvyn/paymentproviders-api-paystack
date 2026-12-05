using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>Transfers.ListAsync</c>.</summary>
public class TransfersListOptions
{
    /// <summary>A flag to indicate if cursor based pagination should be used</summary>
    public bool? UseCursor { get; set; }

    /// <summary>An alphanumeric value returned for every cursor based retrieval, used to retrieve the next set of data</summary>
    public string? Next { get; set; }

    /// <summary>An alphanumeric value returned for every cursor based retrieval, used to retrieve the previous set of data</summary>
    public string? Previous { get; set; }

    /// <summary>The number of records to fetch per request</summary>
    public long? PerPage { get; set; }

    /// <summary>The offset to retrieve data from</summary>
    public long? Page { get; set; }

    /// <summary>The start date</summary>
    public string? From { get; set; }

    /// <summary>The end date</summary>
    public string? To { get; set; }

    /// <summary>Filter transfer by the recipient code</summary>
    public string? Recipient { get; set; }

    /// <summary>Filter transfer by status</summary>
    /// <seealso cref="TransfersListStatus"/>
    public string? Status { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("use_cursor", UseCursor)
            .Add("next", Next)
            .Add("previous", Previous)
            .Add("perPage", PerPage)
            .Add("page", Page)
            .Add("from", From)
            .Add("to", To)
            .Add("recipient", Recipient)
            .Add("status", Status)
            .Values;
}
