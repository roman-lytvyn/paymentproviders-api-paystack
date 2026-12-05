using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class WebhookEndpointsService
{
    private readonly PaystackTransport _transport;

    internal WebhookEndpointsService(PaystackTransport transport) => _transport = transport;

    /// <summary>List the events a webhook endpoint can receive.</summary>
    public Task<PaystackResponse<WebhookEndpointsListEventCatalogResponse>> ListEventCatalogAsync(PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookEndpointsApi.ListEventCatalog(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>List webhook endpoints.</summary>
    public Task<PaystackResponse<WebhookEndpointsListResponse>> ListAsync(WebhookEndpointsListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookEndpointsApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create a webhook endpoint.</summary>
    public Task<PaystackResponse<WebhookEndpointsCreateResponse>> CreateAsync(WebhookEndpointCreateRequest request, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookEndpointsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch a webhook endpoint.</summary>
    public Task<PaystackResponse<WebhookEndpointsGetResponse>> GetAsync(string code, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookEndpointsApi.Get(code, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update a webhook endpoint.</summary>
    public Task<PaystackResponse<WebhookEndpointsUpdateResponse>> UpdateAsync(string code, WebhookEndpointUpdateRequest request, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookEndpointsApi.Update(code, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete a webhook endpoint.</summary>
    public Task<PaystackResponse<WebhookEndpointsDeleteResponse>> DeleteAsync(string code, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookEndpointsApi.Delete(code, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Send a test event to a webhook endpoint.</summary>
    public Task<PaystackResponse<WebhookEndpointsPingResponse>> PingAsync(string code, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookEndpointsApi.Ping(code, _transport.Headers(requestOptions), cancellationToken));
}
