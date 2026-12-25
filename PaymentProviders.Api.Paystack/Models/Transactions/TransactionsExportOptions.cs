using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>Transactions.ExportAsync</c>.</summary>
public class TransactionsExportOptions
{
    /// <summary>The start date</summary>
    public string? From { get; set; }

    /// <summary>The end date</summary>
    public string? To { get; set; }

    /// <summary>Filter by the status of the transaction</summary>
    /// <seealso cref="TransactionsExportStatus"/>
    public string? Status { get; set; }

    /// <summary>Filter by customer ID</summary>
    public decimal? Customer { get; set; }

    /// <summary>Filter by subaccount code</summary>
    public string? SubaccountCode { get; set; }

    /// <summary>Filter by the settlement ID</summary>
    public long? Settlement { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("from", From)
            .Add("to", To)
            .Add("status", Status)
            .Add("customer", Customer)
            .Add("subaccount_code", SubaccountCode)
            .Add("settlement", Settlement)
            .Values;
}
