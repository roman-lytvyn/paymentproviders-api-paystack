using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>Transfers.ExportAsync</c>.</summary>
public class TransfersExportOptions
{
    /// <summary>Export transfer by the recipient code</summary>
    public string? Recipient { get; set; }

    /// <summary>Export transfer by status</summary>
    /// <seealso cref="TransfersExportStatus"/>
    public string? Status { get; set; }

    /// <summary>The start date</summary>
    public string? From { get; set; }

    /// <summary>The end date</summary>
    public string? To { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("recipient", Recipient)
            .Add("status", Status)
            .Add("from", From)
            .Add("to", To)
            .Values;
}
