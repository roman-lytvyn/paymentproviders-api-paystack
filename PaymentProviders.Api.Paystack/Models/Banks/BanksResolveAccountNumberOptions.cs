using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>Banks.ResolveAccountNumberAsync</c>.</summary>
public class BanksResolveAccountNumberOptions
{
    /// <summary>The account number of interest</summary>
    public long? AccountNumber { get; set; }

    /// <summary>The bank code associated with the account number</summary>
    public long? BankCode { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("account_number", AccountNumber)
            .Add("bank_code", BankCode)
            .Values;
}
