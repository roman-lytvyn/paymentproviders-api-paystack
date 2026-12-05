using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class DedicatedAccountsService
{
    private readonly PaystackTransport _transport;

    internal DedicatedAccountsService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Dedicated Accounts. List dedicated virtual accounts available on your integration.</summary>
    public Task<PaystackResponse<DedicatedNubanListResponse>> ListAsync(DedicatedAccountsListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DedicatedAccountsApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Dedicated Account. Create a dedicated virtual account for an existing customer</summary>
    public Task<PaystackResponse<DedicatedNubanCreateResponse>> CreateAsync(DedicatedVirtualAccountCreate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DedicatedAccountsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Assign Dedicated Account. With this endpoint, you can create a customer, validate the customer, and assign a DVA to the customer.</summary>
    public Task<PaystackResponse<Response>> AssignAsync(DedicatedVirtualAccountAssign? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DedicatedAccountsApi.Assign(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Dedicated Account. Get details of a dedicated virtual account on your integration.</summary>
    public Task<PaystackResponse<DedicatedNubanFetchResponse>> GetAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DedicatedAccountsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Deactivate Dedicated Account. Deactivate a dedicated virtual account on your integration.</summary>
    public Task<PaystackResponse<DedicatedNubanDeactivateResponse>> DeactivateAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DedicatedAccountsApi.Deactivate(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Requery Dedicated Account. Requery Dedicated Virtual Account for new transactions</summary>
    public Task<PaystackResponse<Response>> RequeryAsync(DedicatedAccountsRequeryOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DedicatedAccountsApi.Requery(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Split Dedicated Account Transaction. Split a dedicated virtual account transaction with one or more accounts</summary>
    public Task<PaystackResponse<Response>> AddSplitAsync(DedicatedVirtualAccountSplit? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DedicatedAccountsApi.AddSplit(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Remove Split from Dedicated Account. If you've previously set up split payment for transactions on a dedicated virtual account, you can remove it with this endpoint</summary>
    public Task<PaystackResponse<Response>> RemoveSplitAsync(DedicatedVirtualAccountRemoveSplit? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DedicatedAccountsApi.RemoveSplit(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Bank Providers. Get available bank providers for a dedicated virtual account</summary>
    public Task<PaystackResponse<Response>> AvailableProvidersAsync(PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DedicatedAccountsApi.AvailableProviders(_transport.Headers(requestOptions), cancellationToken));
}
