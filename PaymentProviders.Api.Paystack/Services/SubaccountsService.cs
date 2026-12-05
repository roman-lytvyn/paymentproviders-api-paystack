using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class SubaccountsService
{
    private readonly PaystackTransport _transport;

    internal SubaccountsService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Subaccounts. List subaccounts available on your integration</summary>
    public Task<PaystackResponse<SubaccountListResponse>> ListAsync(SubaccountsListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubaccountsApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Subaccount. Create a subacount for a partner</summary>
    public Task<PaystackResponse<SubaccountCreateResponse>> CreateAsync(SubaccountCreate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubaccountsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Subaccount. Get details of a subaccount on your integration</summary>
    public Task<PaystackResponse<SubaccountFetchResponse>> GetAsync(string code, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubaccountsApi.Get(code, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Subaccount. Update a subaccount details on your integration</summary>
    public Task<PaystackResponse<SubaccountUpdateResponse>> UpdateAsync(string code, SubaccountUpdate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubaccountsApi.Update(code, request, _transport.Headers(requestOptions), cancellationToken));
}
