using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackWebhookEventsApi
{
    [Get("/integration/webhooks/events")]
    Task<ApiResponse<WebhookEventsListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/integration/webhooks/events/lookup")]
    Task<ApiResponse<WebhookEventsLookupResponse>> Lookup([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/integration/webhooks/events/{id}")]
    Task<ApiResponse<WebhookEventsGetResponse>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/integration/webhooks/events/resend")]
    Task<ApiResponse<WebhookEventsResendResponse>> Resend([Body] WebhookEventResendRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/integration/webhooks/events/resend-matching")]
    Task<ApiResponse<WebhookEventsResendMatchingResponse>> ResendMatching([Body] WebhookEventResendMatchingRequest request, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
