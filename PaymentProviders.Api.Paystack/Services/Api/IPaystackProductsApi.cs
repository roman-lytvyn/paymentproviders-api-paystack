using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackProductsApi
{
    [Get("/product")]
    Task<ApiResponse<ProductListsResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/product")]
    Task<ApiResponse<ProductCreateResponse>> Create([Body] ProductCreate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/product/{id}")]
    Task<ApiResponse<ProductFetchResponse>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/product/{id}")]
    Task<ApiResponse<ProductUpdateResponse>> Update(string id, [Body] ProductUpdate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/product/{id}")]
    Task<ApiResponse<ProductDeleteResponse>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
