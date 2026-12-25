using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackRefundsApi
{
    [Get("/refund")]
    Task<ApiResponse<RefundListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/refund")]
    Task<ApiResponse<RefundCreateResponse>> Create([Body] RefundCreate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/refund/retry_with_customer_details/{id}")]
    Task<ApiResponse<RefundRetryResponse>> Retry(string id, [Body] RefundRetry? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/refund/{id}")]
    Task<ApiResponse<RefundFetchResponse>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
