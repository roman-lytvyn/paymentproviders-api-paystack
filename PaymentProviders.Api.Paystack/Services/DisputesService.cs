using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class DisputesService
{
    private readonly PaystackTransport _transport;

    internal DisputesService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Disputes. List transaction disputes filed by customers</summary>
    public Task<PaystackResponse<DisputeListResponse>> ListAsync(DisputesListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Dispute. Fetch a transaction dispute</summary>
    public Task<PaystackResponse<DisputeFetchResponse>> GetAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Dispute. Update a transaction dispute</summary>
    public Task<PaystackResponse<DisputeUpdateResponse>> UpdateAsync(string id, DisputeUpdate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Upload URL. Get the URL to upload a dispute evidence</summary>
    public Task<PaystackResponse<DisputeUploadURLResponse>> UploadUrlAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.UploadUrl(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Export Disputes. Export the disputes available on your integration</summary>
    public Task<PaystackResponse<DisputeExportResponse>> ExportAsync(DisputesExportOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Export(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List Transaction Disputes. List all disputes filed for a transaction</summary>
    public Task<PaystackResponse<DisputeListTransactionResponse>> ListByTransactionAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.ListByTransaction(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Resolve Dispute. Resolve a transaction dispute</summary>
    public Task<PaystackResponse<DisputeResolveResponse>> ResolveAsync(string id, DisputeResolve? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Resolve(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Add Evidence. Provide evidence for a dispute</summary>
    public Task<PaystackResponse<DisputeAddEvidenceResponse>> EvidenceAsync(string id, DisputeEvidence? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Evidence(id, request, _transport.Headers(requestOptions), cancellationToken));
}
