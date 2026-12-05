using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>Transactions.ListAsync</c>.</summary>
public class TransactionsListOptions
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

    /// <summary>Filter transaction by status</summary>
    /// <seealso cref="TransactionsListStatus"/>
    public string? Status { get; set; }

    /// <summary>The origin of the payment</summary>
    /// <seealso cref="TransactionsListSource"/>
    public string? Source { get; set; }

    /// <summary>Filter transactions by a terminal ID</summary>
    public string? TerminalId { get; set; }

    /// <summary>Filter transactions by a virtual account number</summary>
    public string? VirtualAccountNumber { get; set; }

    /// <summary>Filter transactions by a customer code</summary>
    public string? CustomerCode { get; set; }

    /// <summary>Filter transactions by a specific amount</summary>
    public long? Amount { get; set; }

    /// <summary>The settlement ID to filter for settled transactions</summary>
    public long? Settlement { get; set; }

    /// <summary>The payment method the customer used to complete the transaction</summary>
    /// <seealso cref="TransactionsListChannel"/>
    public string? Channel { get; set; }

    /// <summary>Filter transaction by subaccount code</summary>
    public string? SubaccountCode { get; set; }

    /// <summary>Filter transaction by split code</summary>
    public string? SplitCode { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("use_cursor", UseCursor)
            .Add("next", Next)
            .Add("previous", Previous)
            .Add("perPage", PerPage)
            .Add("page", Page)
            .Add("from", From)
            .Add("to", To)
            .Add("status", Status)
            .Add("source", Source)
            .Add("terminal_id", TerminalId)
            .Add("virtual_account_number", VirtualAccountNumber)
            .Add("customer_code", CustomerCode)
            .Add("amount", Amount)
            .Add("settlement", Settlement)
            .Add("channel", Channel)
            .Add("subaccount_code", SubaccountCode)
            .Add("split_code", SplitCode)
            .Values;
}
