using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class RefundsService
{
    private readonly PaystackTransport _transport;

    internal RefundsService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Refunds. List previously created refunds</summary>
    public Task<PaystackResponse<RefundListResponse>> ListAsync(RefundsListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Refund. Initiate a refund for a previously completed transaction</summary>
    public Task<PaystackResponse<RefundCreateResponse>> CreateAsync(RefundCreate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retry Refund. Retry a refund with a <c>needs-attention</c> status by providing the bank account details of a customer.</summary>
    public Task<PaystackResponse<RefundRetryResponse>> RetryAsync(string id, RefundRetry? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Retry(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Refund. Get a previously created refund</summary>
    public Task<PaystackResponse<RefundFetchResponse>> GetAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
