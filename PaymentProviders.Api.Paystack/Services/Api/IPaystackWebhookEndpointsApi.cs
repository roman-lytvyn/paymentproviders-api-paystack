using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackWebhookEndpointsApi
{
    [Get("/integration/webhooks/events-catalog")]
    Task<ApiResponse<WebhookEndpointsListEventCatalogResponse>> ListEventCatalog([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/integration/webhooks/endpoints")]
    Task<ApiResponse<WebhookEndpointsListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/integration/webhooks/endpoints")]
    Task<ApiResponse<WebhookEndpointsCreateResponse>> Create([Body] WebhookEndpointCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/integration/webhooks/endpoints/{code}")]
    Task<ApiResponse<WebhookEndpointsGetResponse>> Get(string code, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/integration/webhooks/endpoints/{code}")]
    Task<ApiResponse<WebhookEndpointsUpdateResponse>> Update(string code, [Body] WebhookEndpointUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/integration/webhooks/endpoints/{code}")]
    Task<ApiResponse<WebhookEndpointsDeleteResponse>> Delete(string code, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/integration/webhooks/endpoints/{code}/ping")]
    Task<ApiResponse<WebhookEndpointsPingResponse>> Ping(string code, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
