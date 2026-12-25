using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class BulkChargesService
{
    private readonly PaystackTransport _transport;

    internal BulkChargesService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Bulk Charge Batches. List all bulk charge batches.</summary>
    public Task<PaystackResponse<BulkChargeListResponse>> ListAsync(BulkChargesListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BulkChargesApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Initiate Bulk Charge. Charge multiple customers in batches</summary>
    public Task<PaystackResponse<BulkChargeInitiateResponse>> InitiateAsync(List<BulkChargeInitiate>? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BulkChargesApi.Initiate(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Bulk Charge Batch. This endpoint retrieves a specific batch code. It also returns useful information on its progress by way of the <c>total_charges</c> and <c>pending_charges</c> attributes.</summary>
    public Task<PaystackResponse<BulkChargeFetchResponse>> GetAsync(string code, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BulkChargesApi.Get(code, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List Charges in a Batch. This endpoint retrieves the charges associated with a specified batch code</summary>
    public Task<PaystackResponse<BulkChargeFetchBulkBatchChargesResponse>> ListChargesAsync(string code, BulkChargesListChargesOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BulkChargesApi.ListCharges(code, PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Pause Bulk Charge Batch. Pause the processing of a charge batch</summary>
    public Task<PaystackResponse<BulkChargePauseResponse>> PauseAsync(string code, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BulkChargesApi.Pause(code, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Resume Bulk Charge Batch. Resume the processing of a previously paused charge batch</summary>
    public Task<PaystackResponse<BulkChargeResumeResponse>> ResumeAsync(string code, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BulkChargesApi.Resume(code, _transport.Headers(requestOptions), cancellationToken));
}
