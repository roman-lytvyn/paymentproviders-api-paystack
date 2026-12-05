using System.Collections.Generic;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Optional query parameters of <c>Banks.ListAsync</c>.</summary>
public class BanksListOptions
{
    /// <summary>The country from which to obtain the list of supported banks</summary>
    /// <seealso cref="BanksListCountry"/>
    public string? Country { get; set; }

    /// <summary>The country from which to obtain the list of supported banks</summary>
    /// <seealso cref="BanksListCurrency"/>
    public string? Currency { get; set; }

    /// <summary>A flag to indicate if cursor based pagination should be used</summary>
    public bool? UseCursor { get; set; }

    /// <summary>The number of records to fetch per request</summary>
    public long? PerPage { get; set; }

    /// <summary>The offset to retrieve data from</summary>
    public long? Page { get; set; }

    /// <summary>An alphanumeric value returned for every cursor based retrieval, used to retrieve the next set of data</summary>
    public string? Next { get; set; }

    /// <summary>An alphanumeric value returned for every cursor based retrieval, used to retrieve the previous set of data</summary>
    public string? Previous { get; set; }

    /// <summary>A flag to filter for available banks a customer can make a transfer to complete a payment</summary>
    public bool? PayWithBankTransfer { get; set; }

    /// <summary>A flag to filter for banks a customer can pay directly from</summary>
    public bool? PayWithBank { get; set; }

    /// <summary>A flag to filter the banks that are supported for account verification in South Africa. You need to combine this with either the <c>currency</c> or <c>country</c> filter.</summary>
    public bool? EnabledForVerification { get; set; }

    /// <summary>The type of gateway for a Nigerian bank</summary>
    /// <seealso cref="BanksListGateway"/>
    public string? Gateway { get; set; }

    /// <summary>Type of financial channel</summary>
    /// <seealso cref="BanksListType"/>
    public string? Type { get; set; }

    /// <summary>A flag that returns Nigerian banks with their NIP institution code. The returned value can be used in identifying institutions on NIP.</summary>
    public bool? IncludeNipSortCode { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaystackQuery.From(null)
            .Add("country", Country)
            .Add("currency", Currency)
            .Add("use_cursor", UseCursor)
            .Add("perPage", PerPage)
            .Add("page", Page)
            .Add("next", Next)
            .Add("previous", Previous)
            .Add("pay_with_bank_transfer", PayWithBankTransfer)
            .Add("pay_with_bank", PayWithBank)
            .Add("enabled_for_verification", EnabledForVerification)
            .Add("gateway", Gateway)
            .Add("type", Type)
            .Add("include_nip_sort_code", IncludeNipSortCode)
            .Values;
}
