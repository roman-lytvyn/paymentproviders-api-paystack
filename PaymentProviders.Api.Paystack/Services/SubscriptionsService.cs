using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class SubscriptionsService
{
    private readonly PaystackTransport _transport;

    internal SubscriptionsService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Subscriptions. List all subscriptions available on your integration</summary>
    public Task<PaystackResponse<SubscriptionListResponse>> ListAsync(SubscriptionsListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Subscription. Create a subscription a customer</summary>
    public Task<PaystackResponse<SubscriptionCreateResponse>> CreateAsync(SubscriptionCreate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Subscription. Get details of a customer's subscription</summary>
    public Task<PaystackResponse<SubscriptionFetchResponse>> GetAsync(string code, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Get(code, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Disable Subscription. Disable a subscription on your integration</summary>
    public Task<PaystackResponse<SubscriptionDisableResponse>> DisableAsync(SubscriptionToggle? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Disable(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Enable Subscription. Enable a subscription on your integration</summary>
    public Task<PaystackResponse<Response>> EnableAsync(SubscriptionToggle? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Enable(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Generate Update Subscription Link. Generate a link for updating the card on a subscription</summary>
    public Task<PaystackResponse<Response>> ManageLinkAsync(string code, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.ManageLink(code, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Send Update Subscription Link. Email a customer a link for updating the card on their subscription</summary>
    public Task<PaystackResponse<Response>> ManageEmailAsync(string code, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.ManageEmail(code, _transport.Headers(requestOptions), cancellationToken));
}
