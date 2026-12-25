using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackPaymentPagesApi
{
    [Get("/page")]
    Task<ApiResponse<PageListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/page")]
    Task<ApiResponse<PageCreateResponse>> Create([Body] PageCreate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/page/{id}")]
    Task<ApiResponse<PageFetchResponse>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/page/{id}")]
    Task<ApiResponse<PageUpdateResponse>> Update(string id, [Body] PageUpdate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/page/check_slug_availability/{slug}")]
    Task<ApiResponse<PageCheckSlugAvailabilityResponse>> CheckSlugAvailability(string slug, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/page/{id}/product")]
    Task<ApiResponse<PageAddProductsResponse>> AddProducts(string id, [Body] PageProduct? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
