using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class WebhookEventsService
{
    private readonly PaystackTransport _transport;

    internal WebhookEventsService(PaystackTransport transport) => _transport = transport;

    /// <summary>List sent webhook events.</summary>
    public Task<PaystackResponse<WebhookEventsListResponse>> ListAsync(WebhookEventsListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookEventsApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Find the webhook event of a record.</summary>
    public Task<PaystackResponse<WebhookEventsLookupResponse>> LookupAsync(string reference, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookEventsApi.Lookup(PaystackQuery.From(null).Add("reference", reference).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch a sent webhook event.</summary>
    public Task<PaystackResponse<WebhookEventsGetResponse>> GetAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookEventsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Send webhook events again.</summary>
    public Task<PaystackResponse<WebhookEventsResendResponse>> ResendAsync(WebhookEventResendRequest request, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookEventsApi.Resend(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Send again the webhook events that match a filter, or count them first.</summary>
    public Task<PaystackResponse<WebhookEventsResendMatchingResponse>> ResendMatchingAsync(WebhookEventResendMatchingRequest request, WebhookEventsResendMatchingOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookEventsApi.ResendMatching(request, PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
