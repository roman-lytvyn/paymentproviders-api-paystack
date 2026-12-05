using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class BalanceService
{
    private readonly PaystackTransport _transport;

    internal BalanceService(PaystackTransport transport) => _transport = transport;

    /// <summary>Fetch Balance. Fetch the available balance on your integration</summary>
    public Task<PaystackResponse<BalanceCheckResponse>> GetAsync(PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BalanceApi.Get(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>Balance Ledger. Fetch all pay-ins and pay-outs that occured on your integration</summary>
    public Task<PaystackResponse<BalanceFetchLedgerResponse>> LedgerAsync(BalanceLedgerOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BalanceApi.Ledger(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
