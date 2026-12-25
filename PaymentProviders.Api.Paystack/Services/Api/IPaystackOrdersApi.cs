using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackOrdersApi
{
    [Get("/order")]
    Task<ApiResponse<OrderListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/order")]
    Task<ApiResponse<OrderCreateResponse>> Create([Body] OrderCreate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/order/{id}")]
    Task<ApiResponse<OrderFetchResponse>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/order/product/{id}")]
    Task<ApiResponse<OrderFetchProductResponse>> ListByProduct(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/order/{code}/validate")]
    Task<ApiResponse<OrderValidateResponse>> Validate(string code, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
