using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class SettlementsService
{
    private readonly PaystackTransport _transport;

    internal SettlementsService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Settlements. List settlements made to your settlement accounts</summary>
    public Task<PaystackResponse<Response>> ListAsync(SettlementsListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementsApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Settlement Transactions. Get the transactions that make up a particular settlement</summary>
    public Task<PaystackResponse<Response>> ListTransactionsAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementsApi.ListTransactions(id, _transport.Headers(requestOptions), cancellationToken));
}
