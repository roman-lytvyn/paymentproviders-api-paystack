using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class PlansService
{
    private readonly PaystackTransport _transport;

    internal PlansService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Plans. List all recurring payment plans</summary>
    public Task<PaystackResponse<PlanListResponse>> ListAsync(PlansListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Plan. Create a plan for recurring payments</summary>
    public Task<PaystackResponse<PlanCreateResponse>> CreateAsync(PlanCreate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Plan. Get the details of a payment plan</summary>
    public Task<PaystackResponse<PlanFetchResponse>> GetAsync(string code, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.Get(code, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Plan. Update a plan details on your integration</summary>
    public Task<PaystackResponse<PlanUpdateResponse>> UpdateAsync(string code, PlanUpdate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.Update(code, request, _transport.Headers(requestOptions), cancellationToken));
}
