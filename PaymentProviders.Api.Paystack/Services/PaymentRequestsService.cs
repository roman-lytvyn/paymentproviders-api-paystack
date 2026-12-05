using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class PaymentRequestsService
{
    private readonly PaystackTransport _transport;

    internal PaymentRequestsService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Payment Request. List all previously created payment requests to your customers</summary>
    public Task<PaystackResponse<PaymentRequestListResponse>> ListAsync(PaymentRequestsListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentRequestsApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Payment Request. Create a new payment request by issuing an invoice to a customer</summary>
    public Task<PaystackResponse<PaymentRequestCreateResponse>> CreateAsync(PaymentRequestCreate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentRequestsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Payment Request. Fetch a previously created payment request</summary>
    public Task<PaystackResponse<PaymentRequestListResponse>> GetAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentRequestsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Payment Request. Update a previously created payment request</summary>
    public Task<PaystackResponse<PaymentRequestUpdateResponse>> UpdateAsync(string id, PaymentRequestUpdate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentRequestsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Verify Payment Request. Verify the status of a previously created payment request</summary>
    public Task<PaystackResponse<PaymentRequestVerifyResponse>> VerifyAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentRequestsApi.Verify(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Send Notification. Trigger an email reminder to a customer for a previously created payment request</summary>
    public Task<PaystackResponse<PaymentRequestSendNotificationResponse>> NotifyAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentRequestsApi.Notify(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Payment Request Total. Get the metric of all pending and successful payment requests</summary>
    public Task<PaystackResponse<PaymentRequestTotalResponse>> TotalsAsync(PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentRequestsApi.Totals(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>Finalize Payment Request. Finalise the creation of a draft payment request for a customer</summary>
    public Task<PaystackResponse<PaymentRequestFinalizeResponse>> FinalizeAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentRequestsApi.Finalize(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Archive Payment Request. Archive a payment request to clean up your records. An archived payment request cannot be verified and will not be returned when listing all previously created payment requests.</summary>
    public Task<PaystackResponse<PaymentRequestArchiveResponse>> ArchiveAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentRequestsApi.Archive(id, _transport.Headers(requestOptions), cancellationToken));
}
