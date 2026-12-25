using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackPlansApi
{
    [Get("/plan")]
    Task<ApiResponse<PlanListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/plan")]
    Task<ApiResponse<PlanCreateResponse>> Create([Body] PlanCreate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/plan/{code}")]
    Task<ApiResponse<PlanFetchResponse>> Get(string code, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/plan/{code}")]
    Task<ApiResponse<PlanUpdateResponse>> Update(string code, [Body] PlanUpdate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
