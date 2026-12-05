using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class SplitsService
{
    private readonly PaystackTransport _transport;

    internal SplitsService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Splits. List the transaction splits available on your integration</summary>
    public Task<PaystackResponse<SplitListResponse>> ListAsync(SplitsListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SplitsApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Split. Create a split configuration for transactions</summary>
    public Task<PaystackResponse<SplitCreateResponse>> CreateAsync(SplitCreate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SplitsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Split. Get details of a split configuration for a transaction</summary>
    public Task<PaystackResponse<SplitFetchResponse>> GetAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SplitsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Split. Update a split configuration for transactions</summary>
    public Task<PaystackResponse<SplitUpdateResponse>> UpdateAsync(string id, SplitUpdate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SplitsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Add Subaccount to Split. Add a subaccount to a split configuration, or update the share of an existing subaccount</summary>
    public Task<PaystackResponse<SplitAddUpdateSubaccountResponse>> AddSubaccountAsync(string id, SplitSubaccounts? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SplitsApi.AddSubaccount(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Remove Subaccount from split. Remove a subaccount from a split configuration</summary>
    public Task<PaystackResponse<SplitRemoveSubaccountResponse>> RemoveSubaccountAsync(string id, SplitSubaccounts? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SplitsApi.RemoveSubaccount(id, request, _transport.Headers(requestOptions), cancellationToken));
}
