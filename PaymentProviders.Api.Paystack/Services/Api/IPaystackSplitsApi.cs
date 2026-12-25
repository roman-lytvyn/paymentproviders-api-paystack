using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackSplitsApi
{
    [Get("/split")]
    Task<ApiResponse<SplitListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/split")]
    Task<ApiResponse<SplitCreateResponse>> Create([Body] SplitCreate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/split/{id}")]
    Task<ApiResponse<SplitFetchResponse>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/split/{id}")]
    Task<ApiResponse<SplitUpdateResponse>> Update(string id, [Body] SplitUpdate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/split/{id}/subaccount/add")]
    Task<ApiResponse<SplitAddUpdateSubaccountResponse>> AddSubaccount(string id, [Body] SplitSubaccounts? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/split/{id}/subaccount/remove")]
    Task<ApiResponse<SplitRemoveSubaccountResponse>> RemoveSubaccount(string id, [Body] SplitSubaccounts? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
