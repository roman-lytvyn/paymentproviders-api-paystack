using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackSubscriptionsApi
{
    [Get("/subscription")]
    Task<ApiResponse<SubscriptionListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/subscription")]
    Task<ApiResponse<SubscriptionCreateResponse>> Create([Body] SubscriptionCreate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/subscription/{code}")]
    Task<ApiResponse<SubscriptionFetchResponse>> Get(string code, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/subscription/disable")]
    Task<ApiResponse<SubscriptionDisableResponse>> Disable([Body] SubscriptionToggle? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/subscription/enable")]
    Task<ApiResponse<Response>> Enable([Body] SubscriptionToggle? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/subscription/{code}/manage/link")]
    Task<ApiResponse<Response>> ManageLink(string code, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/subscription/{code}/manage/email")]
    Task<ApiResponse<Response>> ManageEmail(string code, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
