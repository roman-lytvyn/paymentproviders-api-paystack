using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>DedicatedAccounts.RequeryAsync</c>.</summary>
public class DedicatedAccountsRequeryOptions
{
    /// <summary>Virtual account number to requery</summary>
    public string? AccountNumber { get; set; }

    /// <summary>The bank's slug in lowercase, without spaces.</summary>
    public string? ProviderSlug { get; set; }

    /// <summary>The day the transfer was made</summary>
    public string? Date { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("account_number", AccountNumber)
            .Add("provider_slug", ProviderSlug)
            .Add("date", Date)
            .Values;
}
