using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class MiscellaneousService
{
    private readonly PaystackTransport _transport;

    internal MiscellaneousService(PaystackTransport transport) => _transport = transport;

    /// <summary>Resolve Card BIN. Get the details of a card BIN</summary>
    public Task<PaystackResponse<VerificationResolveCardBINResponse>> ResolveCardBinAsync(string bin, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MiscellaneousApi.ResolveCardBin(bin, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List Countries. List all supported countries on Paystack</summary>
    public Task<PaystackResponse<MiscellaneousListCountriesResponse>> ListCountriesAsync(PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MiscellaneousApi.ListCountries(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>List States (AVS). Get a list of states for a country for address verification</summary>
    public Task<PaystackResponse<MiscellaneousListStatesResponse>> ListStatesAsync(MiscellaneousListStatesOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MiscellaneousApi.ListStates(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
