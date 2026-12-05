using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class TransactionsService
{
    private readonly PaystackTransport _transport;

    internal TransactionsService(PaystackTransport transport) => _transport = transport;

    /// <summary>Initialize Transaction. Create a new transaction</summary>
    public Task<PaystackResponse<TransactionInitializeResponse>> InitializeAsync(TransactionInitialize? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Initialize(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Charge Authorization. Charge all authorizations marked as reusable with this endpoint whenever you need to receive payments</summary>
    public Task<PaystackResponse<ChargeAuthorizationResponse>> ChargeAuthorizationAsync(TransactionChargeAuthorization? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.ChargeAuthorization(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Partial Debit. Retrieve part of a payment from a customer</summary>
    public Task<PaystackResponse<TransactionPartialDebitResponse>> PartialDebitAsync(TransactionPartialDebit? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.PartialDebit(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Verify Transaction. Verify a previously initiated transaction using it's reference</summary>
    public Task<PaystackResponse<TransactionVerifyResponse>> VerifyAsync(string reference, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Verify(reference, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List Transactions. List transactions that has occurred on your integration</summary>
    public Task<PaystackResponse<TransactionListResponse>> ListAsync(TransactionsListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Transaction. Fetch a transaction to get its details</summary>
    public Task<PaystackResponse<TransactionFetchResponse>> GetAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Transaction Timeline. Fetch the steps taken from the initiation to the completion of a transaction</summary>
    public Task<PaystackResponse<TransactionTimelineResponse>> TimelineAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Timeline(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Transaction Totals. Get the total amount of all transactions</summary>
    public Task<PaystackResponse<TransactionTotalsResponse>> TotalsAsync(TransactionsTotalsOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Totals(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Export Transactions. Download transactions that occurred on your integration for a specific timeframe</summary>
    public Task<PaystackResponse<TransactionExportResponse>> ExportAsync(TransactionsExportOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Export(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
