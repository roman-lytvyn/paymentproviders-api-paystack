using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>DedicatedAccounts.ListAsync</c>.</summary>
public class DedicatedAccountsListOptions
{
    /// <summary>Status of the dedicated virtual account</summary>
    public bool? Active { get; set; }

    /// <summary>The customer's ID</summary>
    public long? Customer { get; set; }

    /// <summary>The currency of the dedicated virtual account</summary>
    /// <seealso cref="DedicatedAccountsListCurrency"/>
    public string? Currency { get; set; }

    /// <summary>The bank's slug in lowercase, without spaces</summary>
    public string? ProviderSlug { get; set; }

    /// <summary>The bank's ID</summary>
    public string? BankId { get; set; }

    /// <summary>The number of records to fetch per request</summary>
    public long? PerPage { get; set; }

    /// <summary>The offset to retrieve data from</summary>
    public long? Page { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("active", Active)
            .Add("customer", Customer)
            .Add("currency", Currency)
            .Add("provider_slug", ProviderSlug)
            .Add("bank_id", BankId)
            .Add("perPage", PerPage)
            .Add("page", Page)
            .Values;
}
