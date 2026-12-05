using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackDedicatedAccountsApi
{
    [Get("/dedicated_account")]
    Task<ApiResponse<DedicatedNubanListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/dedicated_account")]
    Task<ApiResponse<DedicatedNubanCreateResponse>> Create([Body] DedicatedVirtualAccountCreate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/dedicated_account/assign")]
    Task<ApiResponse<Response>> Assign([Body] DedicatedVirtualAccountAssign? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/dedicated_account/{id}")]
    Task<ApiResponse<DedicatedNubanFetchResponse>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/dedicated_account/{id}")]
    Task<ApiResponse<DedicatedNubanDeactivateResponse>> Deactivate(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/dedicated_account/requery")]
    Task<ApiResponse<Response>> Requery([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/dedicated_account/split")]
    Task<ApiResponse<Response>> AddSplit([Body] DedicatedVirtualAccountSplit? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/dedicated_account/split")]
    Task<ApiResponse<Response>> RemoveSplit([Body] DedicatedVirtualAccountRemoveSplit? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/dedicated_account/available_providers")]
    Task<ApiResponse<Response>> AvailableProviders([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
