using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class TransferRecipientsService
{
    private readonly PaystackTransport _transport;

    internal TransferRecipientsService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Transfer Recipients. List transfer recipients available on your integration</summary>
    public Task<PaystackResponse<TransferRecipientListResponse>> ListAsync(TransferRecipientsListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransferRecipientsApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Transfer Recipient. Creates a new recipient. A duplicate account number will lead to the retrieval of the existing record.</summary>
    public Task<PaystackResponse<TransferRecipientCreateResponse>> CreateAsync(TransferRecipientCreate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransferRecipientsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Bulk Create Transfer Recipient. Create multiple transfer recipients in batches. A duplicate account number will lead to the retrieval of the existing record.</summary>
    public Task<PaystackResponse<TransferRecipientBulkCreateResponse>> BulkAsync(TransferRecipientBulk? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransferRecipientsApi.Bulk(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Transfer recipient. Fetch the details of a transfer recipient</summary>
    public Task<PaystackResponse<TransferRecipientFetchResponse>> GetAsync(string code, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransferRecipientsApi.Get(code, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Transfer Recipient. Update the details of a transfer recipient</summary>
    public Task<PaystackResponse<TransferRecipientUpdateResponse>> UpdateAsync(string code, TransferRecipientUpdate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransferRecipientsApi.Update(code, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete Transfer Recipient. Delete a transfer recipient (sets the transfer recipient to inactive)</summary>
    public Task<PaystackResponse<TransferRecipientDeleteResponse>> DeleteAsync(string code, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransferRecipientsApi.Delete(code, _transport.Headers(requestOptions), cancellationToken));
}
