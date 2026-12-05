using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackStorefrontsApi
{
    [Get("/storefront")]
    Task<ApiResponse<StorefrontListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/storefront")]
    Task<ApiResponse<StorefrontCreateResponse>> Create([Body] StorefrontCreate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/storefront/{id}")]
    Task<ApiResponse<StorefrontFetchResponse>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/storefront/{id}")]
    Task<ApiResponse<StorefrontUpdateResponse>> Update(string id, [Body] StorefrontUpdate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/storefront/{id}")]
    Task<ApiResponse<StorefrontDeleteResponse>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/storefront/verify/{slug}")]
    Task<ApiResponse<Response>> VerifySlug(string slug, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/storefront/{id}/order")]
    Task<ApiResponse<Response>> GetOrders(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/storefront/{id}/product")]
    Task<ApiResponse<Response>> ListProducts(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/storefront/{id}/product")]
    Task<ApiResponse<Response>> AddProducts(string id, [Body] StorefrontAddProducts? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/storefront/{id}/publish")]
    Task<ApiResponse<Response>> Publish(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/storefront/{id}/duplicate")]
    Task<ApiResponse<Response>> Duplicate(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
